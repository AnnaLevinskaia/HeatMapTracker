using SQLite;

namespace HeatMapTracker;

public class LocationService
{
    private SQLiteAsyncConnection? _db;
    private CancellationTokenSource? _cts;

    public bool IsRunning { get; private set; }

    private async Task Init()
    {
        if (_db != null) return;

        var path = Path.Combine(FileSystem.AppDataDirectory, "locations.db3");
        _db = new SQLiteAsyncConnection(path);
        await _db.CreateTableAsync<LocationPoint>();
    }

    public async Task<bool> EnsurePermissions()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        if (status != PermissionStatus.Granted)
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

        return status == PermissionStatus.Granted;
    }

    public async Task Start(int intervalSeconds = 5)
    {
        if (IsRunning) return;

        var ok = await EnsurePermissions();
        if (!ok) return;

        await Init();
        IsRunning = true;

        _cts = new CancellationTokenSource();

        _ = Task.Run(async () =>
        {
            while (!_cts!.IsCancellationRequested)
            {
                try
                {
                    var req = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10));
                    var loc = await Geolocation.GetLocationAsync(req, _cts.Token);

                    if (loc != null)
                    {
                        await _db!.InsertAsync(new LocationPoint
                        {
                            Latitude = loc.Latitude,
                            Longitude = loc.Longitude,
                            TimestampUtc = DateTime.UtcNow
                        });
                    }
                }
                catch { /* keep simple */ }

                await Task.Delay(TimeSpan.FromSeconds(intervalSeconds), _cts.Token);
            }
        });
    }

    public void Stop()
    {
        if (!IsRunning) return;

        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
        IsRunning = false;
    }

    public async Task<List<LocationPoint>> GetAll()
    {
        await Init();
        return await _db!.Table<LocationPoint>()
                         .OrderBy(p => p.TimestampUtc)
                         .ToListAsync();
    }

    public async Task Clear()
    {
        await Init();
        await _db!.DeleteAllAsync<LocationPoint>();
    }
}