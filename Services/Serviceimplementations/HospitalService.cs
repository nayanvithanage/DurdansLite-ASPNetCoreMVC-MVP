using DurdansLite.Models;
using DurdansLite.Repositories.RepositoryInterfaces;
using DurdansLite.Services.ServiceInterfaces;

namespace DurdansLite.Services.Serviceimplementations
{
    public class HospitalService : IHospitalService
    {
        private readonly IHospitalRepository _hospitalRepository;

        public HospitalService(IHospitalRepository hospitalRepository)
        {
            _hospitalRepository = hospitalRepository;
        }

        public async Task<IEnumerable<Hospital>> GetAllHospitalsAsync()
        {
            return await _hospitalRepository.GetAllAsync();
        }

        public async Task<Hospital?> GetHospitalByIdAsync(int id)
        {
            return await _hospitalRepository.GetByIdAsync(id);
        }

        public async Task<Hospital> CreateHospitalAsync(Hospital hospital)
        {
            // Business Rule: Name and Address are required
            if (string.IsNullOrWhiteSpace(hospital.Name))
            {
                throw new InvalidOperationException("Hospital name is required.");
            }

            if (string.IsNullOrWhiteSpace(hospital.Address))
            {
                throw new InvalidOperationException("Hospital address is required.");
            }

            hospital.CreatedDate = DateTime.Now;
            hospital.IsActive = true;
            return await _hospitalRepository.AddAsync(hospital);
        }

        public async Task<Hospital> UpdateHospitalAsync(Hospital hospital)
        {
            if (string.IsNullOrWhiteSpace(hospital.Name))
            {
                throw new InvalidOperationException("Hospital name is required.");
            }

            if (string.IsNullOrWhiteSpace(hospital.Address))
            {
                throw new InvalidOperationException("Hospital address is required.");
            }

            return await _hospitalRepository.UpdateAsync(hospital);
        }

        public async Task<bool> DeleteHospitalAsync(int id)
        {
            var hospital = await _hospitalRepository.GetByIdAsync(id);
            if (hospital == null) return false;

            // Soft delete
            hospital.IsActive = false;
            await _hospitalRepository.UpdateAsync(hospital);
            return true;
        }

        public async Task<IEnumerable<Hospital>> SearchHospitalsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllHospitalsAsync();

            return await _hospitalRepository.SearchByNameAsync(searchTerm);
        }
    }
}
