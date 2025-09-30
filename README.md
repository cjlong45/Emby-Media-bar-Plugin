# Media Bar Plugin for Emby

This plugin adds a featured content bar to your Emby home screen, showcasing your media collection.

## Build Requirements

- .NET SDK 6.0 or higher
- Visual Studio 2022 or Visual Studio Code (optional)

## Build Instructions

### Using PowerShell (Windows)

1. Open PowerShell
2. Navigate to the plugin directory
3. Run the build script:
   ```powershell
   .\build.ps1
   ```
4. The compiled plugin will be available in the `output` directory

### Using Command Line (Windows/Linux/macOS)

1. Open a terminal/command prompt
2. Navigate to the plugin directory
3. Run the following commands:
   ```bash
   dotnet restore
   dotnet build -c Release
   ```
4. The compiled plugin will be available in `bin\Release\netstandard2.0`

### Using Visual Studio

1. Open the project in Visual Studio
2. Select "Release" configuration
3. Build the solution (F6 or Build > Build Solution)
4. The compiled plugin will be available in `bin\Release\netstandard2.0`

## Installation

1. Stop your Emby server
2. Copy `MediaBrowser.Plugins.MediaBar.dll` to the Emby plugins directory:
   - Windows: `%ProgramData%\Emby-Server\plugins`
   - Linux: `/var/lib/emby/plugins` or `/opt/emby-server/plugins`
   - macOS: `/Users/Shared/Emby Server/plugins`
   - Docker: Map a volume to `/config/plugins`
3. Start your Emby server
4. Configure the plugin in Emby Dashboard > Plugins

## Troubleshooting

If you encounter build errors:

1. Make sure you have the correct .NET SDK installed
2. Check that all references are properly resolved
3. Try cleaning the solution and rebuilding
4. Ensure you have the necessary permissions to write to the output directories

If the plugin doesn't appear in Emby:

1. Check the Emby server logs for any errors
2. Verify that the DLL is properly copied to the plugins directory
3. Restart the Emby server
4. Make sure the plugin is enabled in the Emby Dashboard

## Common Build Errors

### Missing References

If you see errors about missing references, make sure the reference DLLs are in the correct location:

```
error CS0246: The type or namespace name 'IHttpRequestHandler' could not be found
```

Solution: Ensure the MediaBrowser.Controller.dll, MediaBrowser.Common.dll, and MediaBrowser.Model.dll files are in the `references` directory.

### Framework Version Issues

If you see errors about targeting a different framework version:

```
error MSB3644: The reference assemblies for .NETStandard,Version=v2.0 were not found.
```

Solution: Install the .NET Standard 2.0 targeting pack:

```
dotnet add package NETStandard.Library -v 2.0.3
```

## License

This plugin is provided under the MIT License.