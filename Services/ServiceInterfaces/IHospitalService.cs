using DurdansLite.Models;

namespace DurdansLite.Services.ServiceInterfaces
{
    public interface IHospitalService
    {
        Task<IEnumerable<Hospital>> GetAllHospitalsAsync();
        Task<Hospital?> GetHospitalByIdAsync(int id);
        Task<Hospital> CreateHospitalAsync(Hospital hospital);
        Task<Hospital> UpdateHospitalAsync(Hospital hospital);
        Task<bool> DeleteHospitalAsync(int id);
        Task<IEnumerable<Hospital>> SearchHospitalsAsync(string searchTerm);
    }
}
