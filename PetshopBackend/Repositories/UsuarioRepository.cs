using Microsoft.EntityFrameworkCore;
using PetshopBackend.Data;
using PetshopBackend.Models;
using PetshopBackend.Repositories.Interfaces;

namespace PetshopBackend.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly PetshopContext _context;

        public UsuarioRepository(PetshopContext context)
        {
            _context = context;
        }

        public async Task<Usuario> GetByIdAsync(int id) =>
            await _context.Usuarios.Include(u => u.Papel).FirstOrDefaultAsync(u => u.Id == id);

        public async Task<Usuario> GetByEmailAsync(string email) =>
            await _context.Usuarios.Include(u => u.Papel).FirstOrDefaultAsync(u => u.Email == email);

        public async Task<IEnumerable<Usuario>> GetAllAsync() =>
            await _context.Usuarios.Include(u => u.Papel).ToListAsync();

        public async Task AddAsync(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
        }
    }
}
