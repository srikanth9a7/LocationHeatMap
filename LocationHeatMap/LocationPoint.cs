using SQLite;

namespace LocationHeatMap;

// Each record holds one GPS position and its timestamp.
[Table("LocationPoints")]
public class LocationPoint
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime RecordedAtUtc { get; set; }
}
