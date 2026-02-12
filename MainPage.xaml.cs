using Microsoft.Maui.Maps;

namespace HeatMapTracker;

public partial class MainPage : ContentPage
{
    private readonly LocationService _service;

    public MainPage(LocationService service)
    {
        InitializeComponent();
        _service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CenterOnUser();
        await DrawHeat();
    }

    private async Task CenterOnUser()
    {
        var ok = await _service.EnsurePermissions();
        if (!ok) return;

        var loc = await Geolocation.GetLastKnownLocationAsync()
                  ?? await Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium));

        if (loc == null) return;

        Map.MoveToRegion(MapSpan.FromCenterAndRadius(
            new Location(loc.Latitude, loc.Longitude),
            Distance.FromKilometers(2)));
    }

    private async Task DrawHeat()
    {
        var points = await _service.GetAll();
        HeatMap.Draw(Map, points);
    }

    private async void OnStartStop(object sender, EventArgs e)
    {
        if (_service.IsRunning)
        {
            _service.Stop();
            StartStopBtn.Text = "Start";
            await DrawHeat();
        }
        else
        {
            await _service.Start(intervalSeconds: 5);
            StartStopBtn.Text = "Stop";
        }
    }

    private async void OnRefresh(object sender, EventArgs e) => await DrawHeat();

    private async void OnClear(object sender, EventArgs e)
    {
        _service.Stop();
        StartStopBtn.Text = "Start";
        await _service.Clear();
        Map.MapElements.Clear();
    }
}