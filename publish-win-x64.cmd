@echo off
setlocal
cd /d "%~dp0"
echo Building DecisionMakingApp EXE...
where dotnet >nul 2>nul
if errorlevel 1 (
  echo ERROR: dotnet SDK was not found in PATH.
  pause
  exit /b 1
)

dotnet restore .\DecisionMakingApp.csproj
if errorlevel 1 (
  echo ERROR: restore failed.
  pause
  exit /b 1
)

dotnet publish .\DecisionMakingApp.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o .\publish\win-x64
if errorlevel 1 (
  echo ERROR: publish failed.
  pause
  exit /b 1
)

echo.
echo DONE
echo EXE: %~dp0publish\win-x64\DecisionMakingApp.exe
pause
