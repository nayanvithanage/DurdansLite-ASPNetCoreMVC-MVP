using DurdansLite.Data;
using DurdansLite.Models;
using DurdansLite.Repositories.RepositoryInterfaces;
using Microsoft.EntityFrameworkCore;

namespace DurdansLite.Repositories.RepositoryImplementations
{
    public class DoctorAvailabilityRepository : Repository<DoctorAvailability>, IDoctorAvailabilityRepository
    {
        public DoctorAvailabilityRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<DoctorAvailability>> GetByDoctorAsync(int doctorId)
        {
            return await _dbSet
                .Include(a => a.Hospital)
                .Where(a => a.DoctorId == doctorId && a.IsActive)
                .OrderBy(a => a.DayOfWeek)
                .ThenBy(a => a.StartTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<DoctorAvailability>> GetByHospitalAsync(int hospitalId)
        {
            return await _dbSet
                .Include(a => a.Doctor)
                .Where(a => a.HospitalId == hospitalId && a.IsActive)
                .OrderBy(a => a.Doctor.Name)
                .ThenBy(a => a.DayOfWeek)
                .ToListAsync();
        }

        public async Task<DoctorAvailability?> GetByDoctorAndDayAsync(int doctorId, int hospitalId, DayOfWeek day)
        {
            return await _dbSet
                .FirstOrDefaultAsync(a => a.DoctorId == doctorId 
                    && a.HospitalId == hospitalId 
                    && a.DayOfWeek == day 
                    && a.IsActive);
        }
    }
}
