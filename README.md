# LocationHeatMap

C# .NET MAUI Android application that records GPS positions and displays a map with a route and location-density overlays.

**University of the Cumberlands** — Software Engineering and Multiplatform App Development.

## What the application does

- Requests foreground location permission after the user taps **Start**
- Samples the device location approximately every six seconds while the app remains open
- Saves latitude, longitude, and UTC timestamp to a local SQLite database using `sqlite-net-pcl`
- Plots saved GPS points on the native `Microsoft.Maui.Controls.Maps` map
- Draws a route and semi-transparent colored circles to approximate density: blue (1–2 visits), yellow (3–4), orange (5–7), red (8+)
- Supports **Stop**, **Clear History**, and restoring saved points on a later launch

The circles are a simple heat-map-style density display, rather than a continuous interpolated heat-map.

## Build instructions

1. Install Visual Studio 2022 with .NET MAUI Android workload.
2. Open `LocationHeatMap.sln` and restore NuGet packages.
3. Enable **Maps SDK for Android** in a Google Cloud project. Google requires a billing-enabled project and an Android-restricted API key.
4. Copy `LocationHeatMap/ConfigTemplates/google_maps_api.xml.example` to `LocationHeatMap/Platforms/Android/Resources/values/google_maps_api.xml`, then replace the placeholder in your **local** copy with your key.
5. Run the solution on an Android emulator with Google Play services (tested with Pixel 5 API 34). Grant precise location access when prompted.
6. For movement testing, use Android Emulator Extended Controls → Location → Routes.

**Do not commit `google_maps_api.xml` or share the API key.** The local resource file and SQLite data files are excluded by `.gitignore`.

**Android app package ID:** `com.companyname.locationheatmap`. The application restriction on the Google Maps key must match this ID and the debug/release signing certificate SHA-1 fingerprint. If you change the app ID, update the restriction accordingly.

## Source files

- [MainPage.xaml](LocationHeatMap/MainPage.xaml) — screen layout and map control
- [MainPage.xaml.cs](LocationHeatMap/MainPage.xaml.cs) — location polling, drawing overlays, button handlers
- [LocationDatabase.cs](LocationHeatMap/LocationDatabase.cs) — SQLite storage
- [LocationPoint.cs](LocationHeatMap/LocationPoint.cs) — database record model
- [MauiProgram.cs](LocationHeatMap/MauiProgram.cs) — Maps initialization
- [AndroidManifest.xml](LocationHeatMap/Platforms/Android/AndroidManifest.xml) — permissions and Google Maps resource reference

## Testing evidence

The project was run on a Pixel 5 API 34 emulator with the native Google map visible. The student supplied screenshots showing foreground tracking, three GPS records, and a simulated Cincinnati route with 30 saved points and blue density overlays. Screenshots and observations are documented separately in the APA 7 report. This repository does not contain private GPS databases or fabricated evidence.

## References

- [Microsoft .NET MAUI Map control](https://learn.microsoft.com/dotnet/maui/user-interface/controls/map)
- [Microsoft .NET MAUI SQLite](https://learn.microsoft.com/dotnet/maui/data-cloud/database-sqlite)
- [Microsoft Geolocation](https://learn.microsoft.com/dotnet/maui/platform-integration/device/geolocation)
- [Google Maps SDK Android API keys](https://developers.google.com/maps/documentation/android-sdk/get-api-key)
