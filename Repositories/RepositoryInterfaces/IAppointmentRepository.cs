using DurdansLite.Models;

namespace DurdansLite.Repositories.RepositoryInterfaces
{
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        Task<IEnumerable<Appointment>> GetByDoctorAsync(int doctorId, DateTime date);
        Task<IEnumerable<Appointment>> GetByPatientAsync(int patientId);
        Task<bool> IsSlotAvailableAsync(int doctorId, DateTime date, TimeSpan time);
        Task<IEnumerable<Appointment>> GetUpcomingAppointmentsAsync();
    }
}
