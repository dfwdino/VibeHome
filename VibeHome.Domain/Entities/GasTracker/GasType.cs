using System.ComponentModel.DataAnnotations;

namespace VibeHome.Domain.Entities.GasTracker
{
    public class GasType
    {
        [Key]
        public int GasTypeId { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;
    }
}
