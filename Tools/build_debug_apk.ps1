<#
.SYNOPSIS
    Builds Builds/Android/BD_MINI_WARRIORS-debug.apk via Unity batchmode.
.DESCRIPTION
    Auto-detects installed Unity 6.7 LTS (6000.7.1f1 preferred) or any Unity 6000.x Editor,
    updates nothing destructively, resolves compatible packages, bootstraps scenes/assets/settings,
    and invokes BDMiniWarriors.EditorTools.ProjectBootstrapper.BuildDebugApk.
#>
param(
    [string]$UnityPath = ""
)

$ErrorActionPreference = "Stop"
$ProjectRoot = Split-Path -Parent $PSScriptRoot
$LogDir = Join-Path $ProjectRoot "Logs"
$ApkOut = Join-Path $ProjectRoot "Builds\Android\BD_MINI_WARRIORS-debug.apk"

function Find-UnityEditor {
    param([string]$Hint)
    if ($Hint -and (Test-Path $Hint)) { return $Hint }

    $cmd = Get-Command "Unity.exe" -ErrorAction SilentlyContinue
    if ($cmd) { return $cmd.Source }

    $hubRoot = Join-Path $env:ProgramFiles "Unity\Hub\Editor"
    if (Test-Path $hubRoot) {
        $preferred = Join-Path $hubRoot "6000.7.1f1\Editor\Unity.exe"
        if (Test-Path $preferred) { return $preferred }

        $found = Get-ChildItem -Path $hubRoot -Directory | Sort-Object Name -Descending | ForEach-Object {
            $exe = Join-Path $_.FullName "Editor\Unity.exe"
            if (Test-Path $exe) { $exe }
        } | Select-Object -First 1
        if ($found) { return $found }
    }
    return $null
}

$UnityExe = Find-UnityEditor -Hint $UnityPath
if (-not $UnityExe) {
    Write-Host ""
    Write-Host "[BLOCKED] Unity Editor is NOT installed on this PC." -ForegroundColor Red
    Write-Host "Cannot produce a real Unity Android APK without Unity 6.7 LTS + Android Build Support." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Install steps:"
    Write-Host "  1. Install Unity Hub:  winget install --id Unity.UnityHub -e"
    Write-Host "  2. Open Unity Hub, sign in with a free Unity Personal account, and activate license."
    Write-Host "  3. Install Unity 6.7 LTS (6000.7.1f1) with these modules checked:"
    Write-Host "       - Android Build Support"
    Write-Host "       - Android SDK & NDK Tools"
    Write-Host "       - OpenJDK"
    Write-Host "  4. Re-run:  powershell -ExecutionPolicy Bypass -File Tools\build_debug_apk.ps1"
    Write-Host ""
    exit 2
}

$AndroidSupportDir = Join-Path (Split-Path -Parent $UnityExe) "Data\PlaybackEngines\AndroidPlayer"
if (-not (Test-Path $AndroidSupportDir)) {
    Write-Host "[BLOCKED] Android Build Support module is missing for: $UnityExe" -ForegroundColor Red
    Write-Host "Add 'Android Build Support' (plus SDK/NDK Tools and OpenJDK) in Unity Hub -> Installs -> Add Modules." -ForegroundColor Yellow
    exit 3
}

New-Item -ItemType Directory -Force -Path $LogDir | Out-Null
$LogPkg = Join-Path $LogDir "unity_packages.log"
$LogBuild = Join-Path $LogDir "unity_android_debug_build.log"

Write-Host "Using Unity Editor: $UnityExe" -ForegroundColor Cyan
Write-Host "Step 1/2: Resolving compatible Unity packages..." -ForegroundColor Cyan
& $UnityExe -batchmode -nographics -quit -projectPath $ProjectRoot `
    -executeMethod BDMiniWarriors.EditorTools.ProjectBootstrapper.ResolveCompatiblePackages `
    -logFile $LogPkg
if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] Package resolution failed (exit $LASTEXITCODE). Check $LogPkg" -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host "Step 2/2: Bootstrapping scenes/assets and building Android Debug APK..." -ForegroundColor Cyan
& $UnityExe -batchmode -nographics -quit -projectPath $ProjectRoot `
    -buildTarget Android `
    -executeMethod BDMiniWarriors.EditorTools.ProjectBootstrapper.BuildDebugApk `
    -logFile $LogBuild
if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] Android Debug APK build failed (exit $LASTEXITCODE). Check $LogBuild" -ForegroundColor Red
    exit $LASTEXITCODE
}

if (Test-Path $ApkOut) {
    $hash = (Get-FileHash -Path $ApkOut -Algorithm SHA256).Hash.ToLowerInvariant()
    $sizeMb = [math]::Round((Get-Item $ApkOut).Length / 1MB, 2)
    Write-Host ""
    Write-Host "[SUCCESS] Built debug APK:" -ForegroundColor Green
    Write-Host "  Path   : $ApkOut"
    Write-Host "  Size   : $sizeMb MB"
    Write-Host "  SHA-256: $hash"
    Write-Host "  Report : Builds\Android\BUILD_REPORT.md"
    exit 0
} else {
    Write-Host "[ERROR] Unity exited 0 but APK was not found at $ApkOut. Check $LogBuild" -ForegroundColor Red
    exit 4
}
