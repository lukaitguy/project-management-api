using ProjektniMenadzmentAPI.Models.Domain;

namespace ProjektniMenadzmentAPI.Repositories.Interfaces
{
    public interface IResursiRepository
    {
        Task<IEnumerable<Resursi>> GetAllAsync();
        Task<Resursi?> GetByIdAsync(Guid id);
        Task<Resursi> CreateAsync(Resursi resurs);
        Task<Resursi?> UpdateAsync(Resursi resurs);
        Task<bool> DeleteAsync(Guid id);
    }
}
