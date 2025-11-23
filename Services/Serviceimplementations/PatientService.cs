using DurdansLite.Models;
using DurdansLite.Repositories.RepositoryInterfaces;
using DurdansLite.Services.ServiceInterfaces;

namespace DurdansLite.Services.Serviceimplementations
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<IEnumerable<Patient>> GetAllPatientsAsync()
        {
            return await _patientRepository.GetAllAsync();
        }

        public async Task<Patient> GetPatientByIdAsync(int id)
        {
            return await _patientRepository.GetByIdAsync(id);
        }

        public async Task<Patient> CreatePatientAsync(Patient patient)
        {
            // Business Rule: Check for duplicate contact number
            var existing = await _patientRepository.GetByContactNumberAsync(patient.ContactNumber);
            if (existing != null)
            {
                throw new InvalidOperationException("Patient with this contact number already exists.");
            }

            patient.CreatedDate = DateTime.Now;
            return await _patientRepository.AddAsync(patient);
        }

        public async Task<Patient> UpdatePatientAsync(Patient patient)
        {
            patient.ModifiedDate = DateTime.Now;
            return await _patientRepository.UpdateAsync(patient);
        }

        public async Task<bool> DeletePatientAsync(int id)
        {
            return await _patientRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Patient>> SearchPatientsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllPatientsAsync();

            return await _patientRepository.SearchByNameAsync(searchTerm);
        }
    }
}
