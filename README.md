# LocationHeatMap — C# .NET MAUI GPS Tracker

University of the Cumberlands course project: **Software Engineering and Multiplatform App Development**.

This Android application uses **C#**, **.NET MAUI Maps**, and **SQLite** to capture GPS readings while the app is in the foreground, retain timestamped locations on the device, and visualize routes with color-coded location-density circles.

## Features
- Location permission request and user-controlled **Start / Stop**
- Coordinates and UTC timestamps saved locally with `sqlite-net-pcl`
- Native `Microsoft.Maui.Controls.Maps` Android map
- Saved history drawn as a route and semi-transparent density circles
- Clear History confirmation and persistent records across launches
- No background location collection and no remote location upload

## Heat-map approach
Recent readings are grouped into approximate 0.0001-degree spatial cells. More readings in a cell result in warmer circle colors: blue, yellow, orange, then red. This is a location-density visualization, not a smoothly interpolated kernel heat map.

## Build
- Visual Studio 2022 with the .NET 8 MAUI/Android workload and an Android emulator
- Restore NuGet packages, including `Microsoft.Maui.Controls.Maps` 8.0.100 and `sqlite-net-pcl` 1.11.285
- Enable Maps SDK for Android in Google Cloud, including required billing; create an Android-restricted Maps key
- Copy `LocationHeatMap/ConfigTemplates/google_maps_api.xml.example` to `LocationHeatMap/Platforms/Android/Resources/values/google_maps_api.xml`
- Replace the placeholder with **your own restricted key**, only on your computer. This local file is ignored by Git.
- Build the Visual Studio solution and run on an Android emulator with Google Play services

**Privacy:** Do not commit a Google Maps API key, GPS database, or identifying location trace. Local secrets and SQLite records are ignored by .gitignore.

## Test evidence
The project was demonstrated by the student on a Pixel 5 API 34 emulator. The app displayed Google Maps and recorded a Cincinnati test route with 30 saved positions and blue density circles. Real emulator screenshots accompany the student's APA 7 Word report. This repository contains source, not fabricated screenshot evidence.

## Documentation
- [Microsoft .NET MAUI Maps](https://learn.microsoft.com/dotnet/maui/user-interface/controls/map?view=net-maui-8.0)
- [Microsoft SQLite database in .NET MAUI](https://learn.microsoft.com/dotnet/maui/data-cloud/database-sqlite)
- [Microsoft Geolocation](https://learn.microsoft.com/dotnet/maui/platform-integration/device/geolocation)
- [Google Maps Android API key](https://developers.google.com/maps/documentation/android-sdk/get-api-key)
