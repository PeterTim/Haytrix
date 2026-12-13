# Builds the release files into .build\release: Haytrix.scr, zip, installer, SHA256SUMS.txt
param(
    [string]$Version, # default: <Version> from Haytrix.csproj
    [string]$InnoVersion = "6.7.3"
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
if (-not $Version) {
    $Version = ([xml](Get-Content "$root\src\Haytrix.csproj" -Raw)).SelectSingleNode("//Version").InnerText
}
$publish = Join-Path $root ".build\publish\release"
$out = Join-Path $root ".build\release"
$inno = Join-Path $root ".build\tools\innosetup-$InnoVersion"

foreach ($dir in $publish, $out) {
    if (Test-Path $dir) { Remove-Item $dir -Recurse -Force }
    New-Item -ItemType Directory $dir | Out-Null
}

dotnet publish "$root\src\Haytrix.csproj" -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true -p:DebugType=none -p:Version=$Version -o $publish
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }

Copy-Item "$publish\Haytrix.exe" "$out\Haytrix.scr"
Compress-Archive -Path "$out\Haytrix.scr", "$root\LICENSE", "$root\README.md" -DestinationPath "$out\Haytrix-$Version-win-x64.zip"

# The Inno Setup compiler comes from NuGet, so nothing has to be installed.
if (-not (Test-Path "$inno\tools\ISCC.exe")) {
    New-Item -ItemType Directory $inno -Force | Out-Null
    $ProgressPreference = "SilentlyContinue"
    Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/tools.innosetup/$InnoVersion/tools.innosetup.$InnoVersion.nupkg" -OutFile "$inno\package.zip" -UseBasicParsing
    Expand-Archive "$inno\package.zip" $inno -Force
}
& "$inno\tools\ISCC.exe" /Qp "/DAppVersion=$Version" "/DSourceDir=$out" "$root\installer\Haytrix.iss"
if ($LASTEXITCODE -ne 0) { throw "Inno Setup failed" }

Get-ChildItem $out -File | Where-Object { $_.Extension -in ".zip", ".exe" } |
    ForEach-Object { "{0}  {1}" -f (Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLower(), $_.Name } |
    Set-Content "$out\SHA256SUMS.txt" -Encoding ascii

Get-ChildItem $out
