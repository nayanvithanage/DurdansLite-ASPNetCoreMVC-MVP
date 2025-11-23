using System.ComponentModel.DataAnnotations;

namespace DurdansLite.Models
{
    public class Hospital
    {
        public int HospitalId { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; }

        [Required, MaxLength(250)]
        public string Address { get; set; }

        [Phone, MaxLength(15)]
        public string? ContactNumber { get; set; }

        [EmailAddress, MaxLength(100)]
        public string? Email { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual ICollection<DoctorAvailability> DoctorAvailabilities { get; set; }
        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}
