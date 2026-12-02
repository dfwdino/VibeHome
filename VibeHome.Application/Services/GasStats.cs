using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.Application.Services
{
    /// <summary>Averages for one car. A value is null when there is not enough data yet.</summary>
    public record CarGasStats(decimal? AverageMpg, decimal? DailyMiles);

    public static class GasStats
    {
        /// <summary>
        /// MPG for each fill-up that closes a full-tank to full-tank stretch, keyed by GasEntryId.
        /// Miles and Gallons are returned so averages can be weighted correctly.
        /// Pass the non-deleted entries of ONE car.
        /// </summary>
        public static Dictionary<int, (decimal Miles, decimal Gallons, decimal Mpg)> MpgByEntry(IEnumerable<GasEntry> carEntries)
        {
            var result = new Dictionary<int, (decimal, decimal, decimal)>();
            decimal? startOdometer = null;
            decimal gallons = 0;

            foreach (var entry in carEntries.OrderBy(e => e.Odometer).ThenBy(e => e.EntryDate))
            {
                // A skipped fill-up means the fuel used since the last full tank is unknown.
                if (entry.MissedPreviousFillUp)
                {
                    startOdometer = null;
                }

                gallons += entry.Gallons;
                if (!entry.IsFullTank)
                {
                    continue;
                }

                if (startOdometer is decimal start && entry.Odometer > start && gallons > 0)
                {
                    var miles = entry.Odometer - start;
                    result[entry.GasEntryId] = (miles, gallons, miles / gallons);
                }

                startOdometer = entry.Odometer;
                gallons = 0;
            }

            return result;
        }

        public static CarGasStats ForCar(IEnumerable<GasEntry> carEntries)
        {
            var entries = carEntries.ToList();

            var stretches = MpgByEntry(entries).Values.ToList();
            decimal? mpg = stretches.Count == 0
                ? null
                : stretches.Sum(s => s.Miles) / stretches.Sum(s => s.Gallons);

            decimal? dailyMiles = null;
            if (entries.Count > 1)
            {
                var days = (decimal)(entries.Max(e => e.EntryDate).Date - entries.Min(e => e.EntryDate).Date).TotalDays;
                if (days > 0)
                {
                    dailyMiles = (entries.Max(e => e.Odometer) - entries.Min(e => e.Odometer)) / days;
                }
            }

            return new CarGasStats(mpg, dailyMiles);
        }
    }
}
