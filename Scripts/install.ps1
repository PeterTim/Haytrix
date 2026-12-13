# Run as administrator
$ErrorActionPreference = "Stop"
& "$PSScriptRoot\build.ps1"
Copy-Item "$PSScriptRoot\..\.build\release\Haytrix.scr" C:\Windows\System32\ -Force
