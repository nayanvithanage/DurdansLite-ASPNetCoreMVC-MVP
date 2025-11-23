using DurdansLite.Models;

namespace DurdansLite.Repositories.RepositoryInterfaces
{
    public interface IDoctorAvailabilityRepository : IRepository<DoctorAvailability>
    {
        Task<IEnumerable<DoctorAvailability>> GetByDoctorAsync(int doctorId);
        Task<IEnumerable<DoctorAvailability>> GetByHospitalAsync(int hospitalId);
        Task<DoctorAvailability> GetByDoctorAndDayAsync(int doctorId, int hospitalId, DayOfWeek day);
    }
}
