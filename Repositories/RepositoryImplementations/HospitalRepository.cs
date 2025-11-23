using DurdansLite.Data;
using DurdansLite.Models;
using DurdansLite.Repositories.RepositoryInterfaces;
using Microsoft.EntityFrameworkCore;

namespace DurdansLite.Repositories.RepositoryImplementations
{
    public class HospitalRepository : Repository<Hospital>, IHospitalRepository
    {
        public HospitalRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Hospital>> GetActiveHospitalsAsync()
        {
            return await _dbSet
                .Where(h => h.IsActive)
                .OrderBy(h => h.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Hospital>> SearchByNameAsync(string name)
        {
            return await _dbSet
                .Where(h => h.Name.Contains(name) && h.IsActive)
                .OrderBy(h => h.Name)
                .ToListAsync();
        }

        public override async Task<IEnumerable<Hospital>> GetAllAsync()
        {
            return await _dbSet
                .Where(h => h.IsActive)
                .OrderBy(h => h.Name)
                .ToListAsync();
        }
    }
}
