# GameDealAPI

ASP.NET Core Web API backend for **GameDealApp**, aggregating game deal and catalog data from external sources such as Steam Store and CheapShark.

## Overview
`GameDealAPI` handles backend requests from `GameDealApp`—including featured deals, game search, and game details—while keeping external API base URLs configurable in `appsettings.json`.

## Running Locally
1. Open the `GameDealAPI` solution or project in Visual Studio (or use the .NET CLI).
2. Check `appsettings.json` / `appsettings.Development.json` and `Properties/launchSettings.json` for your local ports and external API base URLs.
3. Run the API and confirm it is listening before launching `GameDealApp`.

## Configuration
External API base URLs are configured under `ExternalApi` in `appsettings.json` (Steam Store and CheapShark). Keep any private keys or secrets out of `appsettings.json` (use user secrets or environment variables instead).
