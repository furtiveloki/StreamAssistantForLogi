# v2.1.2 - New home and updated libraries

A maintenance release. The project has moved to a new home on GitHub, and the libraries the plugin uses are updated. Nothing changes in how the plugin works, and you don't need to change any settings.

## Changes

- The plugin's author is now shown as Furtive Loki
- The support and home page links now point to the project's new home, `furtiveloki/StreamAssistantForLogi` on GitHub. Report problems and suggestions there
- `Microsoft.Extensions.Logging.Abstractions` 11.0.0 → 11.0.1
- `System.Drawing.Common` 11.0.0 → 11.0.1 (used to draw button images)
- Test project only: `Microsoft.NET.Test.Sdk` 18.12.0 → 18.13.0 and `xunit.runner.visualstudio` 4.0.1 → 4.0.2

## Testing

- 823 unit tests, all passing locally and in CI

## Requirements

- OBS Studio 28.0+ with obs-websocket 5.0+
- Logi Plugin Service installed
- .NET 10.0 SDK (for development only)

## Installation

Download `OBSStudioForLogiPlugin-v2.1.2.lplug4` and install via Logi Options+ or Loupedeck software.
