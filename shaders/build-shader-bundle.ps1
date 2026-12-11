<#
.SYNOPSIS
    Builds the mod's shader asset bundle with the Unity editor installed by the modding toolchain.

.DESCRIPTION
    Runs Unity in batch mode on this project and writes the bundle to shaders/Build. The C# project embeds the bundle
    from there. Unity must be the version the toolchain installed (CSII_UNITYVERSION) and must be activated.
#>
[CmdletBinding()]
param(
    [string]$UnityPath = "C:\Program Files\Unity $env:CSII_UNITYVERSION\Editor\Unity.exe"
)

$ErrorActionPreference = 'Stop'

$projectPath = $PSScriptRoot
$outputPath = Join-Path $projectPath 'Build'
$logPath = Join-Path $projectPath 'Logs\build-shader-bundle.log'

if (-not (Test-Path $UnityPath)) {
    throw "Unity editor not found at '$UnityPath'. Pass -UnityPath or install the toolchain's Unity version."
}

New-Item -ItemType Directory -Force (Split-Path $logPath) | Out-Null

$arguments = @(
    '-batchmode', '-nographics', '-quit',
    # Start-Process joins the arguments without quoting them, and the paths may contain spaces.
    '-projectPath', "`"$projectPath`"",
    '-executeMethod', 'CinematicScreensaver.Shaders.Editor.ShaderBundleBuilder.BuildFromCommandLine',
    '-bundleOutput', "`"$outputPath`"",
    '-logFile', "`"$logPath`""
)

# Not -Wait: that also waits for helper processes Unity leaves running, such as its licensing client.
$process = Start-Process -FilePath $UnityPath -ArgumentList $arguments -PassThru -NoNewWindow
# Reading the handle before the process exits makes ExitCode available afterwards.
$null = $process.Handle
$process.WaitForExit()
if ($process.ExitCode -ne 0) {
    throw "Unity exited with code $($process.ExitCode). See $logPath."
}

Write-Host "Shader bundle written to $outputPath"
