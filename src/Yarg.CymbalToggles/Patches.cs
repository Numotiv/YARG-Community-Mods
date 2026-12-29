using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using PlasticBand.Devices;
using YARG.Core;
using YARG.Core.Chart;
using YARG.Core.Input;
using YARG.Gameplay.Player;

namespace Yarg.CymbalToggles;

internal static class Patches
{
    private const int ActionSlotCount = 16;

    private static readonly FieldInfo PadBackingField =
        AccessTools.Field(typeof(DrumNote), "<Pad>k__BackingField");

    private static readonly FieldInfo PadMaskField =
        AccessTools.Field(typeof(DrumNote), "_padMask");

    private sealed class PlayerFilterState
    {
        public readonly double[] LastAcceptedSec = new double[ActionSlotCount];
        public readonly bool[] HasLastAccepted = new bool[ActionSlotCount];

        public readonly double[] RecentNonKickSec = new double[ActionSlotCount];
        public readonly bool[] HasRecentNonKick = new bool[ActionSlotCount];
        public double BurstSuppressUntilSec = double.NegativeInfinity;

        public void Reset()
        {
            Array.Clear(LastAcceptedSec, 0, LastAcceptedSec.Length);
            Array.Clear(HasLastAccepted, 0, HasLastAccepted.Length);
            Array.Clear(RecentNonKickSec, 0, RecentNonKickSec.Length);
            Array.Clear(HasRecentNonKick, 0, HasRecentNonKick.Length);
            BurstSuppressUntilSec = double.NegativeInfinity;
        }
    }

    private static readonly ConditionalWeakTable<DrumsPlayer, PlayerFilterState> FilterStates = new();

    private static PlayerFilterState GetFilterState(DrumsPlayer player) =>
        FilterStates.GetOrCreateValue(player);

    /// <summary>
    /// Converts disabled Pro Drum cymbals into their matching tom/pad notes on the cloned track
    /// returned by DrumsPlayer.GetNotes(SongChart). Because both the highway visuals and
    /// YargDrumsEngine consume this cloned InstrumentDifficulty, visuals, chords, activations,
    /// lanes, and hit detection all stay 100% in sync.
    /// </summary>
    [HarmonyPatch(typeof(DrumsPlayer), "GetNotes", typeof(SongChart))]
    [HarmonyPostfix]
    private static void DrumsPlayer_GetNotes_Postfix(DrumsPlayer __instance, InstrumentDifficulty<DrumNote> __result)
    {
        if (__instance == null || __result == null)
            return;

        GetFilterState(__instance).Reset();

        if (__instance.Player?.Profile?.CurrentInstrument != Instrument.ProDrums)
            return;

        if (!Plugin.AnyCymbalDisabled)
            return;

        if (PadBackingField == null || PadMaskField == null)
        {
            Plugin.Log.LogError("Could not locate DrumNote Pad/_padMask fields via reflection; skipping cymbal remap.");
            return;
        }

        int convertedNotes = 0;
        int dedupedChildren = 0;
        var notes = __result.Notes;

        for (int i = 0; i < notes.Count; i++)
        {
            DrumNote parent = notes[i];
            if (parent == null)
                continue;

            bool parentChanged = RemapSingleNotePad(parent);
            if (parentChanged)
                convertedNotes++;

            int mask = 1 << (parent.Pad & 31);
            var children = parent.ChildNotes;
            bool anyChildChanged = false;

            if (children != null && children.Count > 0)
            {
                for (int c = children.Count - 1; c >= 0; c--)
                {
                    DrumNote child = children[c];
                    if (child == null)
                        continue;

                    if (RemapSingleNotePad(child))
                    {
                        convertedNotes++;
                        anyChildChanged = true;
                    }

                    int childBit = 1 << (child.Pad & 31);
                    if ((mask & childBit) != 0)
                    {
                        // Chord already had the matching pad (e.g. simultaneous Blue Pad + Blue Cymbal):
                        // collapse the duplicate cleanly and preserve any special flags on the parent.
                        parent.ActivateFlag(child.DrumFlags);
                        parent.ActivateFlag(child.Flags);
                        children.RemoveAt(c);
                        dedupedChildren++;
                        anyChildChanged = true;
                    }
                    else
                    {
                        mask |= childBit;
                        PadMaskField.SetValue(child, childBit);
                    }
                }
            }

            if (parentChanged || anyChildChanged)
            {
                PadMaskField.SetValue(parent, mask);
            }
        }

        Plugin.Log.LogInfo(
            $"Pro Drums track remapped: {convertedNotes} cymbal notes converted to pads" +
            (dedupedChildren > 0 ? $" ({dedupedChildren} duplicate chord notes collapsed)" : "") +
            $" (Yellow={Plugin.StateStr(Plugin.EnableYellowCymbal.Value)}, " +
            $"Blue={Plugin.StateStr(Plugin.EnableBlueCymbal.Value)}, " +
            $"Green={Plugin.StateStr(Plugin.EnableGreenCymbal.Value)})");
    }

    private static bool RemapSingleNotePad(DrumNote note)
    {
        int origPad = note.Pad;
        int newPad = Plugin.RemapDisabledCymbalPad(origPad);
        if (newPad == origPad)
            return false;

        PadBackingField.SetValue(note, newPad);
        PadMaskField.SetValue(note, 1 << (newPad & 31));
        return true;
    }

    /// <summary>
    /// Intercepts drum inputs before they enter YargDrumsEngine and _replayInputs:
    /// - Multi-pad static burst filter (3+ simultaneous non-kick pads)
    /// - Optional velocity gate and per-pad debounce
    /// - Optional diagnostic hit logger
    /// - Disabled Pro Drum cymbal input -> matching pad input remap
    /// Returning true from InterceptInput swallows/drops the input; returning false allows it through.
    /// </summary>
    [HarmonyPatch(typeof(DrumsPlayer), "InterceptInput")]
    [HarmonyPrefix]
    private static bool DrumsPlayer_InterceptInput_Prefix(DrumsPlayer __instance, ref GameInput input, ref bool __result)
    {
        if (__instance == null)
            return true;

        // Release events (raw 32-bit payload == 0) always pass through untouched
        if (input.Integer == 0)
            return true;

        int actionIdx = input.Action;
        DrumsAction action = (DrumsAction)actionIdx;
        bool isKick = action == DrumsAction.Kick;
        double timeSec = input.Time;

        var state = GetFilterState(__instance);

        // Decode velocity from GameInput union (Integer == 1 means pure digital bool press; otherwise Axis is float)
        float inputVel = (input.Integer == 1) ? 1.0f : input.Axis;

        // Read live velocity & simultaneous active pad mask from PlasticBand FourLaneDrumkit if available
        float kitVel = -1f;
        int simultaneousNonKick = 0;
        FourLanePad activeMask = FourLanePad.None;

        var kit = FourLaneDrumkit.current;
        if (kit != null)
        {
            FourLanePad pad = ToFourLanePad(action);
            if (pad != FourLanePad.None)
            {
                var ctrl = kit.GetPad(pad);
                if (ctrl != null)
                {
                    kitVel = ctrl.ReadValue();
                }
            }

            activeMask = kit.GetPadMask();
            FourLanePad nonKickMask = activeMask & ~(FourLanePad.Kick1 | FourLanePad.Kick2);
            simultaneousNonKick = PopCount((uint)nonKickMask);
        }

        float effectiveVel = (kitVel > 0f && kitVel < inputVel) ? kitVel : inputVel;

        // Compute time delta since last accepted hit on this same pad
        double deltaMs = -1.0;
        if (actionIdx >= 0 && actionIdx < ActionSlotCount && state.HasLastAccepted[actionIdx])
        {
            double deltaSec = timeSec - state.LastAcceptedSec[actionIdx];
            if (deltaSec < 0.0)
            {
                // Song restarted or practice section looped backward
                state.Reset();
            }
            else
            {
                deltaMs = deltaSec * 1000.0;
            }
        }

        // Sliding window of recent non-kick hits for multi-pad static burst detection
        int recentWindowCount = 0;
        double burstWindowSec = Plugin.MultiPadBurstWindowMs.Value / 1000.0;
        if (!isKick && actionIdx >= 0 && actionIdx < ActionSlotCount)
        {
            state.RecentNonKickSec[actionIdx] = timeSec;
            state.HasRecentNonKick[actionIdx] = true;

            for (int i = 0; i < ActionSlotCount; i++)
            {
                if (state.HasRecentNonKick[i])
                {
                    double age = timeSec - state.RecentNonKickSec[i];
                    if (age >= 0.0 && age <= burstWindowSec)
                    {
                        recentWindowCount++;
                    }
                    else
                    {
                        state.HasRecentNonKick[i] = false;
                    }
                }
            }
        }

        string blockReason = null;

        // 1. Multi-pad static burst filter (3+ simultaneous non-kick pads)
        if (!isKick && Plugin.BlockMultiPadBursts.Value)
        {
            if (simultaneousNonKick >= 3 || recentWindowCount >= 3 || timeSec <= state.BurstSuppressUntilSec)
            {
                state.BurstSuppressUntilSec = Math.Max(state.BurstSuppressUntilSec, timeSec + burstWindowSec);
                blockReason = $"MultiPadBurst(pkt={simultaneousNonKick}, win={recentWindowCount})";
            }
        }

        // 2. Velocity threshold / noise gate (pads and cymbals; kick pedal excluded)
        if (blockReason == null && !isKick)
        {
            float minVel = Plugin.MinVelocityThreshold.Value;
            if (minVel > 0f && effectiveVel < minVel)
            {
                blockReason = $"VelocityGate({effectiveVel:F3} < {minVel:F2})";
            }
        }

        // 3. Per-pad debounce / lockout window
        if (blockReason == null)
        {
            int debounceMs = Plugin.PadDebounceMs.Value;
            if (debounceMs > 0 && deltaMs >= 0.0 && deltaMs < debounceMs)
            {
                blockReason = $"Debounce({deltaMs:F1}ms < {debounceMs}ms)";
            }
        }

        if (Plugin.LogDrumHits.Value)
        {
            string status = blockReason == null ? "OK" : $"BLOCKED:{blockReason}";
            string dtStr = deltaMs >= 0.0 ? $"{deltaMs:F1}ms" : "first";
            string kitVelStr = kitVel >= 0f ? $"{kitVel:F3}" : "n/a";
            Plugin.Log.LogInfo(
                $"[DrumHit] {action.ToString().PadRight(12)} | inVel={inputVel:F3} kitVel={kitVelStr} effVel={effectiveVel:F3} | " +
                $"dt={dtStr.PadRight(8)} | pktPads={simultaneousNonKick} winPads={recentWindowCount} mask={activeMask} | {status}");
        }

        if (blockReason != null)
        {
            __result = true; // true = intercept & swallow the input
            return false;
        }

        // Record accepted hit timestamp
        if (actionIdx >= 0 && actionIdx < ActionSlotCount)
        {
            state.LastAcceptedSec[actionIdx] = timeSec;
            state.HasLastAccepted[actionIdx] = true;
        }

        // 4. Remap disabled Pro Drum cymbal input to matching pad input (preserving raw 32-bit payload)
        if (Plugin.AnyCymbalDisabled && __instance.Player?.Profile?.CurrentInstrument == Instrument.ProDrums)
        {
            switch (action)
            {
                case DrumsAction.YellowCymbal when !Plugin.EnableYellowCymbal.Value:
                    input = new GameInput(input.Time, (int)DrumsAction.YellowDrum, input.Integer);
                    break;
                case DrumsAction.BlueCymbal when !Plugin.EnableBlueCymbal.Value:
                    input = new GameInput(input.Time, (int)DrumsAction.BlueDrum, input.Integer);
                    break;
                case DrumsAction.GreenCymbal when !Plugin.EnableGreenCymbal.Value:
                    input = new GameInput(input.Time, (int)DrumsAction.GreenDrum, input.Integer);
                    break;
            }
        }

        return true;
    }

    private static FourLanePad ToFourLanePad(DrumsAction action) => action switch
    {
        DrumsAction.Kick => FourLanePad.Kick1,
        DrumsAction.RedDrum => FourLanePad.RedPad,
        DrumsAction.YellowDrum => FourLanePad.YellowPad,
        DrumsAction.BlueDrum => FourLanePad.BluePad,
        DrumsAction.GreenDrum => FourLanePad.GreenPad,
        DrumsAction.YellowCymbal => FourLanePad.YellowCymbal,
        DrumsAction.BlueCymbal => FourLanePad.BlueCymbal,
        DrumsAction.GreenCymbal => FourLanePad.GreenCymbal,
        _ => FourLanePad.None
    };

    private static int PopCount(uint value)
    {
        int count = 0;
        while (value != 0)
        {
            value &= value - 1;
            count++;
        }
        return count;
    }
}
