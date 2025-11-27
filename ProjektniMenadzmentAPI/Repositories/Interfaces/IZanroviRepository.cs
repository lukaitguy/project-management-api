using ProjektniMenadzmentAPI.Models.Domain;

namespace ProjektniMenadzmentAPI.Repositories.Interfaces
{
    public interface IZanroviRepository
    {
        Task<IEnumerable<Zanrovi>> GetAllAsync();
        Task<Zanrovi?> GetByIdAsync(Guid id);
        Task<Zanrovi> CreateAsync(Zanrovi zanr);
        Task<Zanrovi?> UpdateAsync(Zanrovi zanr);
        Task<bool> DeleteAsync(Guid id);
    }
}
