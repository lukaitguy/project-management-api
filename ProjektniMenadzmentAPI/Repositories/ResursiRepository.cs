using Microsoft.EntityFrameworkCore;
using ProjektniMenadzmentAPI.Data.Context;
using ProjektniMenadzmentAPI.Models.Domain;
using ProjektniMenadzmentAPI.Repositories.Interfaces;

namespace ProjektniMenadzmentAPI.Repositories
{
    public class ResursiRepository : IResursiRepository
    {
        private readonly ProjektniMenadzmentDbContext _context;

        public ResursiRepository(ProjektniMenadzmentDbContext context)
        {
            _context = context;
        }
        public async Task<Resursi> CreateAsync(Resursi resurs)
        {
            await _context.Resursis.AddAsync(resurs);
            await _context.SaveChangesAsync();
            return resurs;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var resurs = await _context.Resursis.FirstOrDefaultAsync(r => r.Id == id);

            if(resurs != null)
            {
                _context.Remove(resurs);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<Resursi>> GetAllAsync()
        {
            return await _context.Resursis.ToListAsync();
        }

        public async Task<Resursi?> GetByIdAsync(Guid id)
        {
            return await _context.Resursis.FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Resursi?> UpdateAsync(Resursi resurs)
        {
            var existingResurs = await _context.Resursis.FindAsync(resurs.Id);

            if (existingResurs != null)
            {
                existingResurs.Naziv = resurs.Naziv;
                existingResurs.Opis = resurs.Opis;
                existingResurs.Tip = resurs.Tip;
                existingResurs.Cena = resurs.Cena;

                await _context.SaveChangesAsync();
                return existingResurs;
            }
            return null;
        }
    }
}
