using Microsoft.EntityFrameworkCore;
using PetshopBackend.Data;
using PetshopBackend.Models;
using PetshopBackend.Repositories.Interfaces;

namespace PetshopBackend.Repositories
{
    public class PetRepository : IPetRepository
    {
        private readonly PetshopContext _context;
        public PetRepository(PetshopContext context) => _context = context;

        public async Task<Pet> GetByIdAsync(int id) =>
            await _context.Pets.Include(p => p.Cliente).FirstOrDefaultAsync(p => p.Id == id);

        public async Task<IEnumerable<Pet>> GetAllAsync() =>
            await _context.Pets.Include(p => p.Cliente).ToListAsync();

        public async Task AddAsync(Pet pet)
        {
            await _context.Pets.AddAsync(pet);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Pet pet)
        {
            _context.Pets.Update(pet);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet != null)
            {
                _context.Pets.Remove(pet);
                await _context.SaveChangesAsync();
            }
        }
    }
}
