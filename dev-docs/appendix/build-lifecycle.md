---
description: Verified commands to restore, build, test and run Smartstore
---

# Build and test lifecycle

These commands were verified against the repository at the foundation milestone (net10.0 SDK, Linux). The target is `Smartstore` (ASP.NET Core). SmartStoreNET, Dnn.Platform and mojoportal are reference-only and are never built or run.

## Environment

* SDK: .NET 10 (any 10.0.x). `setup-dotnet.sh` installs the SDK into `~/.dotnet` but needs `sudo`/`apt`; if a 10.0.x SDK is already provided by the environment, do not run it. Offline fallback: use a preinstalled SDK or a pre-populated NuGet cache.
* Environment variables for running: `PORT=5080`, `ASPNETCORE_ENVIRONMENT=Development`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`.
* On Linux without a system libicu, export `LD_LIBRARY_PATH` so that .NET finds an ICU copy (otherwise the app aborts with "Couldn't find a valid ICU package").

## Commands

| Step | Command |
| --- | --- |
| install | `dotnet restore Smartstore.sln` and `dotnet restore Smartstore.Tools.sln -p:EnableWindowsTargeting=true` |
| build | `dotnet build Smartstore.sln -c Release` and `dotnet build Smartstore.Tools.sln -c Release -p:EnableWindowsTargeting=true` |
| run | `dotnet run --no-build -c Release --project src/Smartstore.Web --urls http://localhost:5080` (start in the background) |
| health check | `curl -L -f http://localhost:5080/` (single attempt; add `--retry-all-errors --retry 30 --retry-delay 2` to tolerate start-up time) |
| test | `dotnet test <project> -c Release --no-build` for each project below |

Test projects:

* `test/Smartstore.Tests`
* `test/Smartstore.Core.Tests`
* `test/Smartstore.Web.Tests`
* `tools/Smartstore.Packager.Tests`

Baseline result at the foundation milestone: 730 + 638 + 104 (2 skipped) + 28 tests, all passing. NU190x vulnerability warnings during restore are expected.

## Quirks

* `Smartstore.Tools.sln` contains the Windows Forms packager; on Linux it needs `-p:EnableWindowsTargeting=true`.
* Run the tests with `ASPNETCORE_ENVIRONMENT` unset. The Development environment makes minimal-API bad-request binding throw, which fails `IconKitRegistrationTests`.
* The app is not installed on a fresh checkout (no database configured), so the first request redirects to `/install`, the installation wizard (SQLite can be chosen there). A 2xx after the redirect counts as healthy.
* The Nuke build (`build.sh`, `build.ps1`, `build.cmd`) is the release path and is not needed for the lifecycle above.
