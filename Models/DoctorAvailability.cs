using System.ComponentModel.DataAnnotations;

namespace DurdansLite.Models
{
    public class DoctorAvailability
    {
        public int AvailabilityId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [Required]
        public int HospitalId { get; set; }

        [Required, Range(0, 6)] // 0=Sunday, 6=Saturday
        public DayOfWeek DayOfWeek { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [Range(15, 120)] // 15 min to 2 hours
        public int SlotDurationMinutes { get; set; } = 30;

        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual Doctor Doctor { get; set; }
        public virtual Hospital Hospital { get; set; }
    }
}
