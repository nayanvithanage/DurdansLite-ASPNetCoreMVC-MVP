using DurdansLite.Models;

namespace DurdansLite.Services.ServiceInterfaces
{
    public interface IAppointmentService
    {
        Task<Appointment> BookAppointmentAsync(Appointment appointment);
        Task<IEnumerable<Appointment>> GetAppointmentsByDoctorAsync(int doctorId, DateTime date);
        Task<IEnumerable<Appointment>> GetAppointmentsByPatientAsync(int patientId);
        Task<IEnumerable<Appointment>> GetUpcomingAppointmentsAsync();
        Task<bool> CancelAppointmentAsync(int appointmentId);
        Task<Appointment> RescheduleAppointmentAsync(int appointmentId, DateTime newDate, TimeSpan newTime);
        Task<IEnumerable<TimeSpan>> GetAvailableTimeSlotsAsync(int doctorId, int hospitalId, DateTime date);
    }
}
