using System.ComponentModel.DataAnnotations;

namespace DurdansLite.Models.ViewModels
{
    public class PatientViewModel
    {
        public int PatientId { get; set; }

        [Required, Display(Name = "Patient Name")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [Required, Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required, Display(Name = "Contact Number")]
        [Phone]
        public string ContactNumber { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }
    }
}
