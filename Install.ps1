param(
    [string]$YargInstallDir = "",
    [switch]$NonInteractive
)

$ErrorActionPreference = "Stop"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path

$cymbalDll  = Join-Path $scriptDir "plugins\Yarg.CymbalToggles.dll"
$styleDll   = Join-Path $scriptDir "plugins\Yarg.GameStyleSwitcher.dll"
$careersDir = Join-Path $scriptDir "careers"

$hasCymbal  = Test-Path $cymbalDll
$hasStyle   = Test-Path $styleDll
$hasCareers = (Test-Path $careersDir) -and ((Get-ChildItem -Path $careersDir -Filter "*.json" -ErrorAction SilentlyContinue).Count -gt 0)

Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host "       YARG Community Mods & Careers Installer v1.0       " -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host ""

if (Get-Process -Name "YARG" -ErrorAction SilentlyContinue) {
    Write-Host "[!] YARG is currently running. Please close YARG first, then run this installer again." -ForegroundColor Yellow
    exit 1
}

function Find-YargInstalls {
    $results = @()
    $yarcRoot = Join-Path $env:LOCALAPPDATA "YARC\YARG Installs"
    if (Test-Path $yarcRoot) {
        Get-ChildItem -Path $yarcRoot -Directory | ForEach-Object {
            $inst = Join-Path $_.FullName "installation"
            $exe  = Join-Path $inst "YARG.exe"
            if (Test-Path $exe) {
                $tagFile = Join-Path $_.FullName "tag.txt"
                $tag = if (Test-Path $tagFile) { (Get-Content $tagFile -Raw).Trim() } else { "Unknown" }
                $isNightly = ($tag -match "nightly|b\d{4,}")
                $results += [PSCustomObject]@{
                    Path      = $inst
                    Tag       = $tag
                    Channel   = if ($isNightly) { "Nightly" } else { "Stable" }
                    LastWrite = (Get-Item $exe).LastWriteTime
                }
            }
        }
    }
    return ($results | Sort-Object LastWrite -Descending)
}

function Ensure-BepInEx([string]$installDir) {
    $cacheDir = Join-Path $env:TEMP "YargCommunityInstallerCache"
    New-Item -ItemType Directory -Force -Path $cacheDir | Out-Null

    if (-not (Test-Path (Join-Path $installDir "BepInEx\core\BepInEx.dll"))) {
        $bepZip = Join-Path $cacheDir "BepInEx_win_x64_5.4.23.6.zip"
        if (-not (Test-Path $bepZip)) {
            Write-Host "  Downloading BepInEx 5.4.23.6 (win_x64)..." -ForegroundColor Gray
            Invoke-WebRequest -Uri "https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_win_x64_5.4.23.6.zip" -OutFile $bepZip -UseBasicParsing
        }
        Write-Host "  Installing BepInEx 5..." -ForegroundColor Gray
        Expand-Archive -Path $bepZip -DestinationPath $installDir -Force
    } else {
        Write-Host "  BepInEx 5 already installed." -ForegroundColor DarkGray
    }

    $cm1 = Join-Path $installDir "BepInEx\plugins\ConfigurationManager\ConfigurationManager.dll"
    $cm2 = Join-Path $installDir "BepInEx\plugins\ConfigurationManager.dll"
    if (-not (Test-Path $cm1) -and -not (Test-Path $cm2)) {
        $cmZip = Join-Path $cacheDir "BepInEx.ConfigurationManager_BepInEx5_v19.1.zip"
        if (-not (Test-Path $cmZip)) {
            Write-Host "  Downloading BepInEx.ConfigurationManager v19.1 (F7 menu)..." -ForegroundColor Gray
            Invoke-WebRequest -Uri "https://github.com/BepInEx/BepInEx.ConfigurationManager/releases/download/v19.1/BepInEx.ConfigurationManager_BepInEx5_v19.1.zip" -OutFile $cmZip -UseBasicParsing
        }
        Write-Host "  Installing ConfigurationManager (press F7 in-game)..." -ForegroundColor Gray
        Expand-Archive -Path $cmZip -DestinationPath $installDir -Force
    } else {
        Write-Host "  ConfigurationManager (F7 menu) already installed." -ForegroundColor DarkGray
    }

    # Configure ConfigurationManager hotkey to F7 (works for fresh installs AND upgrading over an existing F1 install!)
    $cfgDir = Join-Path $installDir "BepInEx\config"
    New-Item -ItemType Directory -Force -Path $cfgDir | Out-Null
    $cmCfg = Join-Path $cfgDir "com.bepis.bepinex.configurationmanager.cfg"
    if (Test-Path $cmCfg) {
        $raw = Get-Content -Path $cmCfg -Raw
        if ($raw -match "(?m)^\s*Show config manager\s*=") {
            $updated = [regex]::Replace($raw, "(?m)^\s*Show config manager\s*=.*$", "Show config manager = F7")
        } elseif ($raw -match "(?m)^\s*\[General\]\s*$") {
            $updated = [regex]::Replace($raw, "(?m)^(\s*\[General\]\s*)$", "`$1`r`nShow config manager = F7")
        } else {
            $updated = $raw.TrimEnd() + "`r`n`r`n[General]`r`nShow config manager = F7`r`n"
        }
        Set-Content -Path $cmCfg -Value $updated -Encoding UTF8 -NoNewline
        Write-Host "  [OK] Updated mod menu hotkey -> F7 in com.bepis.bepinex.configurationmanager.cfg" -ForegroundColor Green
    } else {
        @"
[General]
Show config manager = F7
"@ | Set-Content -Path $cmCfg -Encoding UTF8
        Write-Host "  [OK] Set default mod menu hotkey -> F7 in com.bepis.bepinex.configurationmanager.cfg" -ForegroundColor Green
    }
}

function Select-YargInstall([bool]$preferNightly) {
    if (-not [string]::IsNullOrWhiteSpace($YargInstallDir)) {
        if (-not (Test-Path (Join-Path $YargInstallDir "YARG.exe"))) {
            throw "YARG.exe not found in: $YargInstallDir"
        }
        return [PSCustomObject]@{ Path = $YargInstallDir; Tag = "Custom"; Channel = "Unknown" }
    }

    $installs = @(Find-YargInstalls)
    if ($installs.Count -eq 0) {
        Write-Host "Could not auto-detect a YARC Launcher YARG install." -ForegroundColor Yellow
        $manual = Read-Host "Paste the full path to the folder containing YARG.exe"
        $manual = $manual.Trim('"')
        if (-not (Test-Path (Join-Path $manual "YARG.exe"))) {
            throw "YARG.exe not found in: $manual"
        }
        return [PSCustomObject]@{ Path = $manual; Tag = "Manual"; Channel = "Unknown" }
    }

    if ($installs.Count -eq 1 -or $NonInteractive) {
        $pick = if ($preferNightly) { ($installs | Where-Object { $_.Channel -eq "Nightly" } | Select-Object -First 1) } else { $null }
        if (-not $pick) { $pick = $installs[0] }
        Write-Host "Detected YARG ($($pick.Channel) - $($pick.Tag)): $($pick.Path)" -ForegroundColor Green
        return $pick
    }

    Write-Host "Detected YARG installations:" -ForegroundColor White
    for ($i = 0; $i -lt $installs.Count; $i++) {
        $it = $installs[$i]
        Write-Host ("  [{0}] {1,-8} ({2}) - {3}" -f ($i + 1), $it.Channel, $it.Tag, $it.Path)
    }
    Write-Host "  [M] Enter a custom YARG folder path"
    Write-Host ""
    $choice = Read-Host "Select YARG installation number (default: 1)"
    if ([string]::IsNullOrWhiteSpace($choice)) { $choice = "1" }
    if ($choice -match "^[Mm]$") {
        $manual = (Read-Host "Paste the full path to the folder containing YARG.exe").Trim('"')
        if (-not (Test-Path (Join-Path $manual "YARG.exe"))) { throw "YARG.exe not found in: $manual" }
        return [PSCustomObject]@{ Path = $manual; Tag = "Manual"; Channel = "Unknown" }
    }
    $idx = [int]$choice - 1
    if ($idx -lt 0 -or $idx -ge $installs.Count) { throw "Invalid selection." }
    return $installs[$idx]
}

function Install-CymbalMod([string]$installDir) {
    Write-Host ""
    Write-Host "Installing YARG Pro Cymbal Toggles..." -ForegroundColor Cyan
    Ensure-BepInEx $installDir
    $destDir = Join-Path $installDir "BepInEx\plugins\CymbalToggles"
    New-Item -ItemType Directory -Force -Path $destDir | Out-Null
    $legacy = Join-Path $installDir "BepInEx\plugins\Yarg.CymbalToggles.dll"
    if (Test-Path $legacy) { Remove-Item $legacy -Force }
    Copy-Item $cymbalDll (Join-Path $destDir "Yarg.CymbalToggles.dll") -Force
    Write-Host "  [OK] Installed Yarg.CymbalToggles.dll -> $destDir" -ForegroundColor Green
    Write-Host "       Press F7 in YARG to disable any cymbal(s) your drum kit doesn't have!" -ForegroundColor Gray
}

function Install-StyleMod([string]$installDir, [string]$channel) {
    if ($channel -eq "Stable") {
        Write-Host ""
        Write-Host "  [!] Note: YARG Game Style Switcher is built for YARG Nightly (Career Mode + latest APIs)." -ForegroundColor Yellow
        $yn = Read-Host "  Install into this Stable build anyway? (y/N)"
        if ($yn -notmatch "^[Yy]$") {
            Write-Host "  Skipped Game Style Switcher." -ForegroundColor DarkGray
            return
        }
    }
    Write-Host ""
    Write-Host "Installing YARG Game Style Switcher..." -ForegroundColor Cyan
    Ensure-BepInEx $installDir
    $destDir = Join-Path $installDir "BepInEx\plugins\GameStyleSwitcher"
    New-Item -ItemType Directory -Force -Path $destDir | Out-Null
    $legacy = Join-Path $installDir "BepInEx\plugins\Yarg.GameStyleSwitcher.dll"
    if (Test-Path $legacy) { Remove-Item $legacy -Force }
    Copy-Item $styleDll (Join-Path $destDir "Yarg.GameStyleSwitcher.dll") -Force
    Write-Host "  [OK] Installed Yarg.GameStyleSwitcher.dll -> $destDir" -ForegroundColor Green
    Write-Host "       Press F7 in YARG to toggle CareerOnly/Always, Engine Switching, and Video HUD Hide." -ForegroundColor Gray
}

function Install-Careers {
    Write-Host ""
    Write-Host "Installing Classic Career Mode Campaigns (YARG Nightly)..." -ForegroundColor Cyan
    $target = Join-Path $env:USERPROFILE "AppData\LocalLow\YARC\YARG\nightly\custom\careers"
    New-Item -ItemType Directory -Force -Path $target | Out-Null
    $files = Get-ChildItem -Path $careersDir -Filter "*.json"
    foreach ($f in $files) {
        Copy-Item $f.FullName (Join-Path $target $f.Name) -Force
    }
    Write-Host "  [OK] Copied $($files.Count) Career Mode campaigns -> $target" -ForegroundColor Green
}

function Uninstall-Components([string]$installDir) {
    Write-Host ""
    Write-Host "Uninstalling community pack components..." -ForegroundColor Yellow
    if ($installDir) {
        $pathsToRemove = @()
        if ($hasCymbal) {
            $pathsToRemove += (Join-Path $installDir "BepInEx\plugins\CymbalToggles")
            $pathsToRemove += (Join-Path $installDir "BepInEx\plugins\Yarg.CymbalToggles.dll")
        }
        if ($hasStyle) {
            $pathsToRemove += (Join-Path $installDir "BepInEx\plugins\GameStyleSwitcher")
            $pathsToRemove += (Join-Path $installDir "BepInEx\plugins\Yarg.GameStyleSwitcher.dll")
        }
        foreach ($p in $pathsToRemove) {
            if (Test-Path $p) {
                Remove-Item $p -Recurse -Force
                Write-Host "  Removed: $p" -ForegroundColor Gray
            }
        }
    }
    if ($hasCareers) {
        $target = Join-Path $env:USERPROFILE "AppData\LocalLow\YARC\YARG\nightly\custom\careers"
        if (Test-Path $target) {
            Get-ChildItem -Path $careersDir -Filter "*.json" | ForEach-Object {
                $t = Join-Path $target $_.Name
                if (Test-Path $t) {
                    Remove-Item $t -Force
                    Write-Host "  Removed career: $($_.Name)" -ForegroundColor Gray
                }
            }
        }
    }
    Write-Host "  [OK] Uninstall complete. (Your BepInEx install and saved YARG data were left intact.)" -ForegroundColor Green
}

# Build dynamic menu based on what's included in this package
$options = @()
if ($hasCymbal)  { $options += "cymbal" }
if ($hasStyle)   { $options += "style" }
if ($hasCareers) { $options += "careers" }

if ($options.Count -eq 0) {
    throw "No plugin DLLs or career JSONs found next to Install.ps1!"
}

$doCymbal = $false
$doStyle = $false
$doCareers = $false
$doUninstall = $false

if ($NonInteractive) {
    $doCymbal = $hasCymbal
    $doStyle = $hasStyle
    $doCareers = $hasCareers
} elseif ($options.Count -eq 1) {
    # Standalone single-component zip
    $only = $options[0]
    Write-Host "Ready to install:" -ForegroundColor White
    if ($only -eq "cymbal")  { Write-Host "  - YARG Pro Cymbal Toggles & Anti-Static Filter (Stable & Nightly)" -ForegroundColor Green }
    if ($only -eq "style")   { Write-Host "  - YARG Game Style Switcher + Video Intro Fix (Nightly)" -ForegroundColor Green }
    if ($only -eq "careers") { Write-Host "  - 33 Authentic Classic Guitar Hero & Rock Band Career Campaigns (Nightly)" -ForegroundColor Green }
    Write-Host ""
    $ans = Read-Host "Press ENTER to install, or type U to uninstall"
    if ($ans -match "^[Uu]$") {
        $doUninstall = $true
    } else {
        $doCymbal = ($only -eq "cymbal")
        $doStyle = ($only -eq "style")
        $doCareers = ($only -eq "careers")
    }
} else {
    Write-Host "Choose what to install:" -ForegroundColor White
    Write-Host "  [A] Install EVERYTHING included in this pack (Recommended)" -ForegroundColor Green
    if ($hasCymbal)  { Write-Host "  [1] YARG Pro Cymbal Toggles (Stable & Nightly)" }
    if ($hasStyle)   { Write-Host "  [2] YARG Game Style Switcher (Nightly)" }
    if ($hasCareers) { Write-Host "  [3] 33 Authentic Classic Career Campaigns (Nightly)" }
    Write-Host "  [U] Uninstall previously installed components" -ForegroundColor DarkYellow
    Write-Host ""
    $sel = Read-Host "Enter choice (e.g. A, 1, or 1,2,3) [default: A]"
    if ([string]::IsNullOrWhiteSpace($sel)) { $sel = "A" }
    if ($sel -match "^[Uu]$") {
        $doUninstall = $true
    } elseif ($sel -match "^[Aa]$") {
        $doCymbal = $hasCymbal
        $doStyle = $hasStyle
        $doCareers = $hasCareers
    } else {
        $tokens = $sel -split "[,\s]+"
        if ($tokens -contains "1" -and $hasCymbal)  { $doCymbal = $true }
        if ($tokens -contains "2" -and $hasStyle)   { $doStyle = $true }
        if ($tokens -contains "3" -and $hasCareers) { $doCareers = $true }
    }
}

$needsYargDir = $doCymbal -or $doStyle -or ($doUninstall -and ($hasCymbal -or $hasStyle))
$chosenYarg = $null
if ($needsYargDir) {
    $chosenYarg = Select-YargInstall ($doStyle -and -not $doCymbal)
}

if ($doUninstall) {
    Uninstall-Components $(if ($chosenYarg) { $chosenYarg.Path } else { "" })
    exit 0
}

if ($doCymbal)  { Install-CymbalMod $chosenYarg.Path }
if ($doStyle)   { Install-StyleMod $chosenYarg.Path $chosenYarg.Channel }
if ($doCareers) { Install-Careers }

Write-Host ""
Write-Host "==========================================================" -ForegroundColor Green
Write-Host "  All done! Launch YARG and press F7 for mod settings.    " -ForegroundColor Green
Write-Host "==========================================================" -ForegroundColor Green
