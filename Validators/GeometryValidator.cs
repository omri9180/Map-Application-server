using MapApplication.Api.Models;

namespace MapApplication.Api.Validators;

public static class GeometryValidator
{
    public static bool IsValidCoordinate(double[]? coordinates)
    {
        if (coordinates == null || coordinates.Length != 2)
        {
            return false;
        }

        double lon = coordinates[0];
        double lat = coordinates[1];

        return double.IsFinite(lon) &&
               double.IsFinite(lat) &&
               lon >= -180 && lon <= 180 &&
               lat >= -90 && lat <= 90;
    }

    public static bool IsValidPoint(PointGeometry? geometry)
    {
        return geometry != null &&
               geometry.Type == "Point" &&
               IsValidCoordinate(geometry.Coordinates);
    }

    public static bool IsValidPolygon(PolygonGeometry? geometry)
    {
        if (geometry == null ||
            geometry.Type != "Polygon" ||
            geometry.Coordinates == null ||
            geometry.Coordinates.Length == 0)
        {
            return false;
        }

        foreach (var ring in geometry.Coordinates)
        {
            if (ring == null || ring.Length < 4)
            {
                return false;
            }

            if (!ring.All(IsValidCoordinate))
            {
                return false;
            }

            if (!ring[0].SequenceEqual(ring[^1]))
            {
                return false;
            }

            var uniquePoints = ring
                .SkipLast(1)
                .Select(point => (point[0], point[1]))
                .Distinct()
                .Count();

            if (uniquePoints < 3)
            {
                return false;
            }
        }

        return true;
    }
}