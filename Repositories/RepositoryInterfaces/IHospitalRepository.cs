using DurdansLite.Models;

namespace DurdansLite.Repositories.RepositoryInterfaces
{
    public interface IHospitalRepository : IRepository<Hospital>
    {
        Task<IEnumerable<Hospital>> GetActiveHospitalsAsync();
        Task<IEnumerable<Hospital>> SearchByNameAsync(string name);
    }
}
