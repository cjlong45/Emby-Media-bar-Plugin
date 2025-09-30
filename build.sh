#!/bin/bash

# Build script for MediaBar plugin

echo "Building MediaBar plugin..."

# Create output directory
mkdir -p output

# Copy resources to the project directory
cp slideshowpure.js .
cp slideshowpure.css .

# Build the plugin
dotnet build -c Release

# Copy the DLL to the output directory
cp bin/Release/netstandard2.0/MediaBrowser.Plugins.MediaBar.dll output/

echo "Build complete. The plugin DLL is in the output directory."