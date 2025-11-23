using System.ComponentModel.DataAnnotations;

namespace DurdansLite.Models.ViewModels
{
    public class DoctorDto
    {
        public int DoctorId { get; set; }
        
        [Required(ErrorMessage = "Doctor name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string Name { get; set; } = null!;
        
        [Required(ErrorMessage = "Specialization is required")]
        [StringLength(100, ErrorMessage = "Specialization cannot exceed 100 characters")]
        public string Specialization { get; set; } = null!;
        
        [Required(ErrorMessage = "Consultation fee is required")]
        [Range(0.01, 100000, ErrorMessage = "Consultation fee must be between 0.01 and 100,000")]
        public decimal ConsultationFee { get; set; }
        
        [Phone(ErrorMessage = "Invalid phone number format")]
        [StringLength(15, ErrorMessage = "Contact number cannot exceed 15 characters")]
        public string? ContactNumber { get; set; }
        
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string? Email { get; set; }
        
        public bool IsActive { get; set; } = true;
    }
}
