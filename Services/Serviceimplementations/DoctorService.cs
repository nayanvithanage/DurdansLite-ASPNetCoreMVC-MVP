using DurdansLite.Models;
using DurdansLite.Repositories.RepositoryInterfaces;
using DurdansLite.Services.ServiceInterfaces;

namespace DurdansLite.Services.Serviceimplementations
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IDoctorAvailabilityRepository _availabilityRepository;

        public DoctorService(
            IDoctorRepository doctorRepository,
            IDoctorAvailabilityRepository availabilityRepository)
        {
            _doctorRepository = doctorRepository;
            _availabilityRepository = availabilityRepository;
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctorsAsync()
        {
            return await _doctorRepository.GetAllAsync();
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            return await _doctorRepository.GetByIdAsync(id);
        }

        public async Task<Doctor> CreateDoctorAsync(Doctor doctor)
        {
            // Business Rule: Consultation fee must be positive
            if (doctor.ConsultationFee <= 0)
            {
                throw new InvalidOperationException("Consultation fee must be greater than zero.");
            }

            doctor.CreatedDate = DateTime.Now;
            doctor.IsActive = true;
            return await _doctorRepository.AddAsync(doctor);
        }

        public async Task<Doctor> UpdateDoctorAsync(Doctor doctor)
        {
            if (doctor.ConsultationFee <= 0)
            {
                throw new InvalidOperationException("Consultation fee must be greater than zero.");
            }

            return await _doctorRepository.UpdateAsync(doctor);
        }

        public async Task<bool> DeleteDoctorAsync(int id)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id);
            if (doctor == null) return false;

            // Soft delete
            doctor.IsActive = false;
            await _doctorRepository.UpdateAsync(doctor);
            return true;
        }

        public async Task<IEnumerable<Doctor>> GetDoctorsBySpecializationAsync(string specialization)
        {
            if (string.IsNullOrWhiteSpace(specialization))
                return await GetAllDoctorsAsync();

            return await _doctorRepository.GetBySpecializationAsync(specialization);
        }

        public async Task<bool> SetAvailabilityAsync(DoctorAvailability availability)
        {
            // Business Rule: Start time must be before end time
            if (availability.StartTime >= availability.EndTime)
            {
                throw new InvalidOperationException("Start time must be before end time.");
            }

            // Business Rule: Slot duration must be reasonable
            if (availability.SlotDurationMinutes < 15 || availability.SlotDurationMinutes > 120)
            {
                throw new InvalidOperationException("Slot duration must be between 15 and 120 minutes.");
            }

            availability.IsActive = true;
            await _availabilityRepository.AddAsync(availability);
            return true;
        }
    }
}
