using System.ComponentModel.DataAnnotations;

namespace DurdansLite.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required, MaxLength(100)]
        public string Specialization { get; set; } = null!;

        [Required, Range(0.01, 100000)]
        public decimal ConsultationFee { get; set; }

        [Phone, MaxLength(15)]
        public string? ContactNumber { get; set; }

        [EmailAddress, MaxLength(100)]
        public string? Email { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual ICollection<DoctorAvailability> Availabilities { get; set; }  
        public virtual ICollection<Appointment> Appointments { get; set; } 
    }
}
