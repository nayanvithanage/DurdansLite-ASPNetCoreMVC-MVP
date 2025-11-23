using System.ComponentModel.DataAnnotations;

namespace DurdansLite.Models.ViewModels
{
    public class AppointmentViewModel
    {
        public int AppointmentId { get; set; }

        [Required, Display(Name = "Patient")]
        public int PatientId { get; set; }

        [Required, Display(Name = "Doctor")]
        public int DoctorId { get; set; }

        [Required, Display(Name = "Hospital")]
        public int HospitalId { get; set; }

        [Required, Display(Name = "Appointment Date")]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }

        [Required, Display(Name = "Time Slot")]
        public TimeSpan AppointmentTime { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
