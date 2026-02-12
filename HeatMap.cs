using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace HeatMapTracker;

public static class HeatMap
{
    private const double CellSize = 0.001; // ~111m lat

    public static void Draw(Map map, List<LocationPoint> points)
    {
        map.MapElements.Clear();
        if (points.Count == 0) return;

        var groups = points
            .GroupBy(p => (
                Lat: Math.Round(p.Latitude / CellSize) * CellSize,
                Lon: Math.Round(p.Longitude / CellSize) * CellSize
            ))
            .Select(g => new { g.Key.Lat, g.Key.Lon, Count = g.Count() })
            .ToList();

        var max = groups.Max(g => g.Count);

        foreach (var g in groups)
        {
            var intensity = (double)g.Count / max; // 0..1
            var alpha = (int)(60 + intensity * 160);
            var radius = 30 + intensity * 120;

            map.MapElements.Add(new Circle
            {
                Center = new Location(g.Lat, g.Lon),
                Radius = new Distance(radius),
                FillColor = Color.FromRgba(255, 0, 0, alpha),
                StrokeColor = Colors.Transparent
            });
        }
    }
}