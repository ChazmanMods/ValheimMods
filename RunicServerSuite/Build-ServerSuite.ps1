param([string]$Configuration = "Release", [string]$OutputDirectory = "$PSScriptRoot\..\artifacts\Thunderstore\RunicServerSuite-1.0.0")
$ErrorActionPreference = "Stop"
$repo = Split-Path -Parent $PSScriptRoot
dotnet build "$repo\RunicProduction\RunicProduction.csproj" -c $Configuration --no-restore
dotnet build "$repo\RunicCharacterVault\RunicCharacterVault.csproj" -c $Configuration --no-restore
New-Item -ItemType Directory -Force -Path "$OutputDirectory\BepInEx\plugins\RunicServerSuite" | Out-Null
Copy-Item "$repo\RunicProduction\bin\$Configuration\netstandard2.1\RunicProduction.dll" "$OutputDirectory\BepInEx\plugins\RunicServerSuite\"
Copy-Item "$repo\RunicCharacterVault\bin\$Configuration\netstandard2.1\RunicCharacterVault.dll" "$OutputDirectory\BepInEx\plugins\RunicServerSuite\"
Copy-Item "$PSScriptRoot\manifest.json", "$PSScriptRoot\README.md" "$OutputDirectory\"
$zip = "$OutputDirectory.zip"
if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip -Force }
Compress-Archive -Path "$OutputDirectory\*" -DestinationPath $zip -CompressionLevel Optimal
Write-Host "Created $zip"
