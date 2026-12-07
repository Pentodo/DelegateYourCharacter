$ErrorActionPreference = "Stop"

$RootDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$ProjectPath = Join-Path $RootDir "src\DelegateYourCharacter\DelegateYourCharacter.csproj"
$SubModuleXmlPath = Join-Path $RootDir "src\DelegateYourCharacter\SubModule.xml"
$BuildOutputDir = Join-Path $RootDir "src\DelegateYourCharacter\bin\Release"
$BuiltDllPath = Join-Path $BuildOutputDir "DelegateYourCharacter.dll"

$ReleaseRoot = Join-Path $RootDir "release"
$ModuleStageRoot = Join-Path $ReleaseRoot "Modules\DelegateYourCharacter"
$ModuleBinDir = Join-Path $ModuleStageRoot "bin\Win64_Shipping_Client"

Write-Host "Building DelegateYourCharacter (Release)..."
dotnet build $ProjectPath -c Release --no-restore
if ($LASTEXITCODE -ne 0) {
    throw "dotnet build failed with exit code $LASTEXITCODE"
}

if (-not (Test-Path $BuiltDllPath)) {
    throw "Built DLL not found at $BuiltDllPath"
}

# Validate SubModule.xml and read version
[xml]$xmlCheck = Get-Content -Path $SubModuleXmlPath -Raw
if ($xmlCheck.Module.Id.value -ne "DelegateYourCharacter") {
    throw "Unexpected Module Id in SubModule.xml"
}
$Version = $xmlCheck.Module.Version.value
if ([string]::IsNullOrWhiteSpace($Version)) {
    throw "Missing Module Version in SubModule.xml"
}
$ZipPath = Join-Path $ReleaseRoot "DelegateYourCharacter-$Version.zip"

# Clean and recreate release staging folder
$StageModulesDir = Join-Path $ReleaseRoot "Modules"
if (Test-Path $StageModulesDir) {
    Remove-Item -Path $StageModulesDir -Recurse -Force
}
Get-ChildItem -Path $ReleaseRoot -Filter "DelegateYourCharacter-*.zip" -ErrorAction SilentlyContinue | Remove-Item -Force

New-Item -ItemType Directory -Path $ModuleBinDir -Force | Out-Null

Copy-Item -Path $SubModuleXmlPath -Destination (Join-Path $ModuleStageRoot "SubModule.xml") -Force
Copy-Item -Path $BuiltDllPath -Destination (Join-Path $ModuleBinDir "DelegateYourCharacter.dll") -Force

# Verify only DelegateYourCharacter.dll is in bin\Win64_Shipping_Client
$dllFiles = Get-ChildItem -Path $ModuleBinDir -File
if ($dllFiles.Count -ne 1 -or $dllFiles[0].Name -ne "DelegateYourCharacter.dll") {
    throw "Unexpected files in ${ModuleBinDir}: $($dllFiles.Name -join ', ')"
}

# Build ZIP using forward slashes for Vortex / Nexus Mods compatibility
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$zipStream = [System.IO.File]::Open($ZipPath, [System.IO.FileMode]::Create)
try {
    $archive = New-Object System.IO.Compression.ZipArchive($zipStream, [System.IO.Compression.ZipArchiveMode]::Create, $false)
    try {
        $filesToPack = @(
            @{ Source = (Join-Path $ModuleStageRoot "SubModule.xml"); Entry = "Modules/DelegateYourCharacter/SubModule.xml" },
            @{ Source = (Join-Path $ModuleBinDir "DelegateYourCharacter.dll"); Entry = "Modules/DelegateYourCharacter/bin/Win64_Shipping_Client/DelegateYourCharacter.dll" }
        )
        foreach ($item in $filesToPack) {
            [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $item.Source, $item.Entry, [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
        }
    }
    finally {
        $archive.Dispose()
    }
}
finally {
    $zipStream.Dispose()
}

Write-Host "Release package created successfully:"
Write-Host "  Folder: $ModuleStageRoot"
Write-Host "  Zip:    $ZipPath"
