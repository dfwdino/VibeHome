using System.ComponentModel.DataAnnotations;

namespace VibeHome.Domain.Entities.GasTracker
{
    public class GasEntry
    {
        [Key]
        public int GasEntryId { get; set; }

        [Range(1, int.MaxValue)]
        public int CarId { get; set; }

        [Range(1, int.MaxValue)]
        public int GasStationId { get; set; }

        [Range(1, int.MaxValue)]
        public int GasTypeId { get; set; }

        public DateTime EntryDate { get; set; }

        [Range(0.1, 9999999.9)]
        public decimal Odometer { get; set; }

        [Range(0.01, 999999.99)]
        public decimal TotalPrice { get; set; }

        [Range(0.001, 9999.999)]
        public decimal Gallons { get; set; }

        // Where the phone was when the fill-up was logged (null if unavailable).
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        public bool IsFullTank { get; set; } = true;
        public bool MissedPreviousFillUp { get; set; }

        [MaxLength(255)]
        public string? Notes { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;
    }
}
