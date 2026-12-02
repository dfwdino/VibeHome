using Microsoft.JSInterop;
using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.UI.Shared
{
    public class GasPosition
    {
        public bool Success { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Accuracy { get; set; }
        public string? Error { get; set; }

        public decimal LatitudeValue => Math.Round((decimal)Latitude, 6);
        public decimal LongitudeValue => Math.Round((decimal)Longitude, 6);
    }

    public static class GasLocation
    {
        // How close you must be for a saved station to be picked for you.
        public const double MatchRadiusMeters = 200;

        public static async Task<GasPosition> GetPositionAsync(IJSRuntime js)
        {
            try
            {
                return await js.InvokeAsync<GasPosition>("gasTracker.getPosition");
            }
            catch (Exception ex) when (ex is JSException or TaskCanceledException or JSDisconnectedException)
            {
                return new GasPosition { Error = "Your location could not be found." };
            }
        }

        public static GasStation? FindNearest(IEnumerable<GasStation> stations, GasPosition position)
        {
            return stations
                .Where(s => s.Latitude != null && s.Longitude != null)
                .Select(s => new { Station = s, Meters = Distance(position.Latitude, position.Longitude, (double)s.Latitude!, (double)s.Longitude!) })
                .Where(x => x.Meters <= MatchRadiusMeters)
                .OrderBy(x => x.Meters)
                .Select(x => x.Station)
                .FirstOrDefault();
        }

        // Haversine distance in meters.
        private static double Distance(double lat1, double lon1, double lat2, double lon2)
        {
            const double earthRadius = 6371000;
            static double Rad(double degrees) => degrees * Math.PI / 180;

            var a = Math.Pow(Math.Sin(Rad(lat2 - lat1) / 2), 2)
                    + Math.Cos(Rad(lat1)) * Math.Cos(Rad(lat2)) * Math.Pow(Math.Sin(Rad(lon2 - lon1) / 2), 2);
            return 2 * earthRadius * Math.Asin(Math.Sqrt(a));
        }
    }
}
