@echo off
echo Building MediaBar Plugin for Emby...

:: Clean previous build artifacts
if exist bin rmdir /s /q bin
if exist obj rmdir /s /q obj

:: Restore dependencies
echo Restoring dependencies...
dotnet restore

:: Build the project
echo Building project...
dotnet build -c Release

:: Check if build was successful
if %ERRORLEVEL% neq 0 (
    echo Build failed with exit code %ERRORLEVEL%
    exit /b %ERRORLEVEL%
)

:: Copy the output DLL to a convenient location
echo Copying output files...
if not exist output mkdir output
copy bin\Release\netstandard2.0\MediaBrowser.Plugins.MediaBar.dll output\

echo Build completed successfully!
echo Plugin DLL is available at: output\MediaBrowser.Plugins.MediaBar.dll