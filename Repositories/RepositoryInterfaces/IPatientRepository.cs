using DurdansLite.Models;

namespace DurdansLite.Repositories.RepositoryInterfaces
{
    public interface IPatientRepository : IRepository<Patient>
    {
        Task<IEnumerable<Patient>> SearchByNameAsync(string name);
        Task<Patient> GetByContactNumberAsync(string contactNumber);
    }
}
