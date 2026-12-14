param([string]$UnityPath = 'D:\Unity\Editors\6000.3.15f1\Editor\Unity.exe', [switch]$Validate)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$aliasRoot = Join-Path ([IO.Path]::GetTempPath()) 'MarioAndroidProject'
$buildLog = Join-Path ([IO.Path]::GetTempPath()) 'mario-android-build.log'
if (Test-Path -LiteralPath $aliasRoot) {
    $link = Get-Item -LiteralPath $aliasRoot -Force
    if ($link.LinkType -ne 'Junction' -or $link.Target -ne $projectRoot) {
        throw "Build alias already belongs to another directory: $aliasRoot"
    }
} else {
    New-Item -ItemType Junction -Path $aliasRoot -Value $projectRoot | Out-Null
}
try {
    $method = if ($Validate) { 'MarioWarpValidation.BuildAndroid' } else { 'MarioAndroidBuild.Build' }
    $arguments = "-batchmode -quit -buildTarget Android -projectPath `"$aliasRoot`" -executeMethod $method -logFile `"$buildLog`""
    $process = Start-Process -FilePath $UnityPath -ArgumentList $arguments -WindowStyle Hidden -Wait -PassThru
    if ($process.ExitCode -ne 0 -or !(Select-String -LiteralPath $buildLog -Pattern 'MARIO_ANDROID_BUILD_PASS' -Quiet)) {
        throw "Android build failed. See $buildLog"
    }
    Write-Output (Join-Path $projectRoot 'Builds\Android\超级马里奥选关版.apk')
} finally {
    $link = Get-Item -LiteralPath $aliasRoot -Force -ErrorAction SilentlyContinue
    if ($link -and $link.LinkType -eq 'Junction' -and $link.Target -eq $projectRoot) {
        # Remove only the verified junction, never recurse into the project.
        [IO.Directory]::Delete($aliasRoot)
    }
}
