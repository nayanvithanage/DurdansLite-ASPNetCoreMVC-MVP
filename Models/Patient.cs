using System.ComponentModel.DataAnnotations;

namespace DurdansLite.Models
{
    public class Patient
    {
        // Primary Key
        public int PatientId { get; set; }

        // Required Properties
        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required, Phone, MaxLength(15)]
        public string ContactNumber { get; set; } = null!;

        // Optional Properties
        [EmailAddress, MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        // Audit Fields
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }

        // Navigation Properties
        public virtual ICollection<Appointment> Appointments { get; set; } = null!;

        // Computed Properties
        public int Age => DateTime.Now.Year - DateOfBirth.Year;
    }
}
