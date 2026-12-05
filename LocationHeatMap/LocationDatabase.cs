using Microsoft.Maui.Storage;
using SQLite;

namespace LocationHeatMap;

// Store points in the application's private SQLite database.
public sealed class LocationDatabase
{
    private readonly SQLiteAsyncConnection _connection;
    private readonly SemaphoreSlim _initializeLock = new(1, 1);
    private bool _initialized;

    public LocationDatabase()
    {
        var path = Path.Combine(FileSystem.AppDataDirectory, "location_history.db3");
        _connection = new SQLiteAsyncConnection(path);
    }

    private async Task InitializeAsync()
    {
        if (_initialized) return;
        await _initializeLock.WaitAsync();
        try
        {
            if (!_initialized)
            {
                await _connection.CreateTableAsync<LocationPoint>();
                _initialized = true;
            }
        }
        finally
        {
            _initializeLock.Release();
        }
    }

    public async Task<List<LocationPoint>> GetAllAsync()
    {
        await InitializeAsync();
        return await _connection.Table<LocationPoint>()
            .OrderBy(point => point.Id).ToListAsync();
    }

    public async Task SaveAsync(LocationPoint point)
    {
        await InitializeAsync();
        await _connection.InsertAsync(point);
    }

    public async Task DeleteAllAsync()
    {
        await InitializeAsync();
        await _connection.DeleteAllAsync<LocationPoint>();
    }
}
