using Microsoft.EntityFrameworkCore;
using ProjektniMenadzmentAPI.Data.Context;
using ProjektniMenadzmentAPI.Models.Domain;
using ProjektniMenadzmentAPI.Repositories.Interfaces;

namespace ProjektniMenadzmentAPI.Repositories
{
    public class ZanroviRepository : IZanroviRepository
    {
        private readonly ProjektniMenadzmentDbContext _context;

        public ZanroviRepository(ProjektniMenadzmentDbContext context)
        {
            _context = context;
        }
        public async Task<Zanrovi> CreateAsync(Zanrovi zanr)
        {
            await _context.Zanrovis.AddAsync(zanr);
            await _context.SaveChangesAsync();

            return zanr;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var zanr = await _context.Zanrovis.FirstOrDefaultAsync(z => z.Id == id);

            if (zanr != null)
            {
                _context.Zanrovis.Remove(zanr);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<IEnumerable<Zanrovi>> GetAllAsync()
        {
            return await _context.Zanrovis.ToListAsync();
        }

        public async Task<Zanrovi?> GetByIdAsync(Guid id)
        {
            return await _context.Zanrovis.FirstOrDefaultAsync(z => z.Id == id);
        }

        public async Task<Zanrovi?> UpdateAsync(Zanrovi zanr)
        {
            var existingZanr = await _context.Zanrovis.FindAsync(zanr.Id);

            if(existingZanr != null)
            {
                existingZanr.Naziv = zanr.Naziv;
                await _context.SaveChangesAsync();
                return existingZanr;
            }

            return null;

        }
    }
}
