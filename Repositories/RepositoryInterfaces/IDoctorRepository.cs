using DurdansLite.Models;

namespace DurdansLite.Repositories.RepositoryInterfaces
{
    public interface IDoctorRepository : IRepository<Doctor>
    {
        Task<IEnumerable<Doctor>> GetBySpecializationAsync(string specialization);
        Task<IEnumerable<Doctor>> GetActiveDoctorsAsync();
        Task<Doctor> GetWithAvailabilitiesAsync(int doctorId);
    }
}
