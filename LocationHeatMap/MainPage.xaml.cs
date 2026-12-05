using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Maps;

namespace LocationHeatMap;

public partial class MainPage : ContentPage
{
    private readonly LocationDatabase _database = new();
    private readonly List<LocationPoint> _points = new();
    private CancellationTokenSource? _trackingCancellation;
    private bool _dataLoaded;
    private bool _centerOnNextPoint = true;

    public MainPage()
    {
        InitializeComponent();
        Loaded += OnPageLoaded;
    }

    // Restore location history when the page opens.
    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        if (_dataLoaded)
            return;

        try
        {
            _points.AddRange(await _database.GetAllAsync());
            _dataLoaded = true;
            CountLabel.Text = $"Saved Locations: {_points.Count}";
            StatusLabel.Text = "Status: Ready to track";
            StartButton.IsEnabled = true;
            ClearButton.IsEnabled = true;
            DrawLocationOverlays();

            if (_points.Count > 0)
            {
                var last = _points[^1];
                MoveMapTo(last.Latitude, last.Longitude);
                _centerOnNextPoint = false;
            }
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Database error: {ex.Message}";
        }
    }

    private async void OnStartClicked(object sender, EventArgs e)
    {
        if (!_dataLoaded || _trackingCancellation is not null)
            return;

        try
        {
            // Ask for foreground GPS permission only when the user starts.
            var permission = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (permission != PermissionStatus.Granted)
                permission = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (permission != PermissionStatus.Granted)
            {
                StatusLabel.Text = "Status: Location permission not granted";
                return;
            }

            var source = new CancellationTokenSource();
            _trackingCancellation = source;
            StartButton.IsEnabled = false;
            StopButton.IsEnabled = true;
            ClearButton.IsEnabled = false;
            StatusLabel.Text = "Status: Tracking (app must stay open)";

            // Run a cancellable polling loop without blocking the UI.
            _ = TrackAsync(source);
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Cannot start tracking: {ex.Message}";
        }
    }

    private async Task TrackAsync(CancellationTokenSource source)
    {
        try
        {
            await CaptureLocationAsync(source.Token);

            // Capture a reading around every six seconds.
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(6));
            while (await timer.WaitForNextTickAsync(source.Token))
                await CaptureLocationAsync(source.Token);
        }
        catch (OperationCanceledException)
        {
            // Stopping the tracker cancels the loop.
        }
        catch (Exception ex)
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                StatusLabel.Text = $"Tracking error: {ex.Message}";
            });
        }
        finally
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                if (_trackingCancellation == source)
                {
                    _trackingCancellation = null;
                    StartButton.IsEnabled = true;
                    StopButton.IsEnabled = false;
                    ClearButton.IsEnabled = true;
                    if (!StatusLabel.Text.StartsWith("Tracking error:"))
                        StatusLabel.Text = "Status: Stopped";
                }
            });
            source.Dispose();
        }
    }

    private async Task CaptureLocationAsync(CancellationToken token)
    {
        var request = new GeolocationRequest(
            GeolocationAccuracy.Best, TimeSpan.FromSeconds(12));
        Location? current = await Geolocation.Default.GetLocationAsync(request, token);

        if (current is null)
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                StatusLabel.Text = "Status: Waiting for GPS signal...";
            });
            return;
        }

        var point = new LocationPoint
        {
            Latitude = current.Latitude,
            Longitude = current.Longitude,
            RecordedAtUtc = DateTime.UtcNow
        };

        // Save first, then update the map and counter.
        await _database.SaveAsync(point);

        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            _points.Add(point);
            CountLabel.Text = $"Saved Locations: {_points.Count}";
            StatusLabel.Text = "Status: Tracking (app must stay open)";
            DrawLocationOverlays();
            if (_centerOnNextPoint || _points.Count == 1)
            {
                MoveMapTo(point.Latitude, point.Longitude);
                _centerOnNextPoint = false;
            }
        });
    }

    private void DrawLocationOverlays()
    {
        TrackingMap.MapElements.Clear();
        TrackingMap.Pins.Clear();

        // Limit drawing to the 300 latest points.
        var recent = _points.TakeLast(300).ToList();
        if (recent.Count == 0)
            return;

        if (recent.Count > 1)
        {
            var route = new Polyline
            {
                StrokeColor = Color.FromArgb("#3047C5"),
                StrokeWidth = 3
            };
            foreach (var point in recent)
                route.Geopath.Add(new Location(point.Latitude, point.Longitude));
            TrackingMap.MapElements.Add(route);
        }

        // Roughly 11-meter cells provide a simple heat-density indicator.
        var cells = recent.GroupBy(point => new
        {
            Latitude = Math.Round(point.Latitude, 4),
            Longitude = Math.Round(point.Longitude, 4)
        });

        foreach (var cell in cells)
        {
            int visits = cell.Count();
            Color color = visits >= 8 ? Color.FromArgb("#AAE53935") :
                          visits >= 5 ? Color.FromArgb("#88FF7043") :
                          visits >= 3 ? Color.FromArgb("#88FFD54F") :
                                        Color.FromArgb("#880078D7");

            TrackingMap.MapElements.Add(new Circle
            {
                Center = new Location(cell.Key.Latitude, cell.Key.Longitude),
                Radius = Distance.FromMeters(28),
                StrokeColor = Colors.Transparent,
                StrokeWidth = 0,
                FillColor = color
            });
        }

        var latest = recent[^1];
        TrackingMap.Pins.Add(new Pin
        {
            Label = "Latest recorded location",
            Address = latest.RecordedAtUtc.ToLocalTime().ToString("g"),
            Location = new Location(latest.Latitude, latest.Longitude),
            Type = PinType.Place
        });
    }

    private void MoveMapTo(double latitude, double longitude)
    {
        TrackingMap.MoveToRegion(MapSpan.FromCenterAndRadius(
            new Location(latitude, longitude), Distance.FromKilometers(0.8)));
    }

    private void OnStopClicked(object sender, EventArgs e)
    {
        _trackingCancellation?.Cancel();
        StopButton.IsEnabled = false;
    }

    private async void OnClearClicked(object sender, EventArgs e)
    {
        if (!_dataLoaded || _trackingCancellation is not null)
            return;

        bool confirmed = await DisplayAlert(
            "Clear saved locations?",
            "This will permanently delete locally recorded GPS points.",
            "Delete", "Cancel");

        if (!confirmed) return;

        try
        {
            ClearButton.IsEnabled = false;
            await _database.DeleteAllAsync();
            _points.Clear();
            TrackingMap.MapElements.Clear();
            TrackingMap.Pins.Clear();
            _centerOnNextPoint = true;
            CountLabel.Text = "Saved Locations: 0";
            StatusLabel.Text = "Status: History cleared";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Could not clear history: {ex.Message}";
        }
        finally
        {
            ClearButton.IsEnabled = true;
        }
    }

    protected override void OnDisappearing()
    {
        // Tracking is foreground-only.
        _trackingCancellation?.Cancel();
        base.OnDisappearing();
    }
}
