param([Parameter(Mandatory)][string]$Version,[switch]$FromArchive)
$ErrorActionPreference = "Stop"
if ($Version -notmatch '^\d+\.\d+\.\d+\.\d+[a-z]?$') { throw "Invalid version" }
$files = @('RotationSolver.dll','RotationSolver.json','RotationSolver.deps.json','ECommons.dll','RebornMaterial.dll','HiganbanaWhitelist.json','RestrictedDotNameIds.json')
if (!$FromArchive) {
  $paths = $files | ForEach-Object { (Resolve-Path "bin/Release/$_").Path }
  Compress-Archive -LiteralPath ($paths + @('COPYING','COPYING.LESSER','licenses/ECommons.md','THIRD-PARTY.md')) -DestinationPath latest.zip -Force
}
$check = "obj/check-$([guid]::NewGuid())"
Expand-Archive latest.zip $check
foreach ($file in $files) { if (!(Test-Path "$check/$file")) { throw "Missing $file" } }
$entry = Get-Content "$check/RotationSolver.json" -Raw | ConvertFrom-Json -AsHashtable
$assembly = [Reflection.AssemblyName]::GetAssemblyName((Resolve-Path "$check/RotationSolver.dll").Path)
if ($entry.InternalName -ne 'RotationSolver' -or $assembly.Name -ne $entry.InternalName -or $entry.AssemblyVersion -ne $assembly.Version.ToString() -or [Diagnostics.FileVersionInfo]::GetVersionInfo((Resolve-Path "$check/RotationSolver.dll").Path).ProductVersion -cne $Version -or $entry.DalamudApiLevel -ne 15) { throw 'Version or API mismatch' }
$url = "https://github.com/yumimoin/RotationSolverRebornCustom/releases/download/$Version/latest.zip"
$entry.DownloadLinkInstall = $url
$entry.DownloadLinkUpdate = $url
$entry.LastUpdate = [DateTimeOffset]::UtcNow.ToUnixTimeSeconds()
$entry.IsHide = $false
ConvertTo-Json -InputObject @($entry) -Depth 16 | Set-Content pluginmaster.json -Encoding utf8NoBOM
