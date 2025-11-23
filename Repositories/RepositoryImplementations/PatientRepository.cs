using DurdansLite.Data;
using DurdansLite.Models;
using DurdansLite.Repositories.RepositoryInterfaces;
using Microsoft.EntityFrameworkCore;

namespace DurdansLite.Repositories.RepositoryImplementations
{
    public class PatientRepository : Repository<Patient>, IPatientRepository
    {
        public PatientRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Patient>> SearchByNameAsync(string name)
        {
            return await _dbSet
                .Where(p => p.Name.Contains(name))
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Patient> GetByContactNumberAsync(string contactNumber)
        {
            return await _dbSet
                .FirstOrDefaultAsync(p => p.ContactNumber == contactNumber);
        }

        public override async Task<IEnumerable<Patient>> GetAllAsync()
        {
            return await _dbSet
                .OrderBy(p => p.Name)
                .ToListAsync();
        }
    }
}
