$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
Write-Host "Building DecisionMakingApp EXE..."
dotnet restore .\DecisionMakingApp.csproj
dotnet publish .\DecisionMakingApp.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o .\publish\win-x64
Write-Host ""
Write-Host "DONE"
Write-Host "EXE: $PSScriptRoot\publish\win-x64\DecisionMakingApp.exe"
Read-Host "Press Enter to exit"
