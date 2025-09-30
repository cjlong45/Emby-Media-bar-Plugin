# Quick Installation Guide for Media Bar Plugin

This guide provides step-by-step instructions for building and installing the Media Bar plugin for Emby.

## Building the Plugin

### Option 1: Using the Batch File (Recommended for Windows)

1. Open Command Prompt
2. Navigate to the plugin directory:
   ```
   cd C:\Users\cjlon\Desktop\70c978e1-9ebd-47e6-93c3-931e81774180
   ```
3. Run the build script:
   ```
   build.bat
   ```
4. The compiled plugin will be available in the `output` directory

### Option 2: Using PowerShell (Windows)

1. Open PowerShell
2. Navigate to the plugin directory:
   ```powershell
   cd C:\Users\cjlon\Desktop\70c978e1-9ebd-47e6-93c3-931e81774180
   ```
3. Run the build script:
   ```powershell
   .\build.ps1
   ```
4. The compiled plugin will be available in the `output` directory

### Option 3: Using Command Line Directly

1. Open Command Prompt
2. Navigate to the plugin directory:
   ```
   cd C:\Users\cjlon\Desktop\70c978e1-9ebd-47e6-93c3-931e81774180
   ```
3. Run the following commands:
   ```
   dotnet restore
   dotnet build -c Release
   ```
4. The compiled plugin will be available in `bin\Release\netstandard2.0`

## Installing the Plugin

1. Stop your Emby server
   - Open Emby Server Manager
   - Click "Stop"
   
2. Copy the plugin DLL to the Emby plugins directory:
   - Windows: `%ProgramData%\Emby-Server\plugins`
   - Typically: `C:\ProgramData\Emby-Server\plugins`
   
3. Start your Emby server
   - Open Emby Server Manager
   - Click "Start"
   
4. Configure the plugin:
   - Open Emby in your browser
   - Go to Dashboard > Plugins
   - Find "Media Bar" in the list
   - Click the gear icon to configure

## Troubleshooting

If you encounter build errors:

1. Make sure you have the .NET SDK installed
   - Download from: https://dotnet.microsoft.com/download
   
2. Check for missing references:
   - Make sure the reference DLLs are in the correct location
   - The `references` folder should contain:
     - MediaBrowser.Controller.dll
     - MediaBrowser.Common.dll
     - MediaBrowser.Model.dll

3. If the plugin doesn't appear in Emby:
   - Check the Emby server logs for errors
   - Verify the DLL is in the correct plugins directory
   - Restart the Emby server