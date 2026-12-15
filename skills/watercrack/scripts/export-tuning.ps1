# Exports the tuning data in a Unity project's ScriptableObjects to JSON in Unity batch mode, for the WaterCrack skill.
# Usage: .\export-tuning.ps1 -Project C:\Path\To\Project -Types "EnemyData,WeaponData" [-Out WaterCrackExports] [-Unity C:\Path\To\Unity.exe]
#        .\export-tuning.ps1 -Project C:\Path\To\Project -All
# Close the project in the Unity Editor first: batch mode cannot open a project that is already open.
param(
    [Parameter(Mandatory = $true)][string]$Project,
    [string]$Types = "",
    [switch]$All,
    [string]$Out = "",
    [string]$Unity = ""
)

$ErrorActionPreference = "Stop"

if (-not $All -and $Types -eq "") { throw "Pass -Types `"TypeA,TypeB`" or -All." }

if ($Unity -eq "") {
    $versionLine = Select-String -Path (Join-Path $Project "ProjectSettings\ProjectVersion.txt") -Pattern "^m_EditorVersion:\s*(.+)$"
    $version = $versionLine.Matches[0].Groups[1].Value.Trim()
    $Unity = "C:\Program Files\Unity\Hub\Editor\$version\Editor\Unity.exe"
}

if (-not (Test-Path $Unity)) { throw "Unity not found at $Unity. Pass -Unity with the path to Unity.exe." }

$arguments = @(
    "-batchmode", "-nographics",
    "-projectPath", $Project,
    "-executeMethod", "LudoGrade.WaterCrack.Editor.TuningExporter.RunFromCommandLine",
    "-logFile", "-"
)
if ($All) { $arguments += "-watercrackAll" } else { $arguments += @("-watercrackTypes", $Types) }
if ($Out -ne "") { $arguments += @("-watercrackOut", $Out) }

& $Unity @arguments | Select-String "\[WaterCrack\]"
exit $LASTEXITCODE
