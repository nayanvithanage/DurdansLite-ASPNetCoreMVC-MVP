using DurdansLite.Data;
using DurdansLite.Models;
using DurdansLite.Repositories.RepositoryInterfaces;
using Microsoft.EntityFrameworkCore;

namespace DurdansLite.Repositories.RepositoryImplementations
{
    public class DoctorRepository : Repository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Doctor>> GetBySpecializationAsync(string specialization)
        {
            return await _dbSet
                .Where(d => d.Specialization.Contains(specialization) && d.IsActive)
                .OrderBy(d => d.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Doctor>> GetActiveDoctorsAsync()
        {
            return await _dbSet
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .ToListAsync();
        }

        public async Task<Doctor?> GetWithAvailabilitiesAsync(int doctorId)
        {
            return await _dbSet
                .Include(d => d.Availabilities)
                .ThenInclude(a => a.Hospital)
                .FirstOrDefaultAsync(d => d.DoctorId == doctorId);
        }

        public override async Task<IEnumerable<Doctor>> GetAllAsync()
        {
            return await _dbSet
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .ToListAsync();
        }
    }
}
