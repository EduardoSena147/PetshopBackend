using Microsoft.EntityFrameworkCore;
using PetshopBackend.Data;
using PetshopBackend.Models;
using PetshopBackend.Repositories.Interfaces;

namespace PetshopBackend.Repositories
{
    public class AgendamentoRepository : IAgendamentoRepository
    {
        private readonly PetshopContext _context;
        public AgendamentoRepository(PetshopContext context) => _context = context;

        public async Task<Agendamento> GetByIdAsync(int id) =>
            await _context.Agendamentos
                .Include(a => a.Pet)
                .Include(a => a.CriadoPor)
                .Include(a => a.Tosador)
                .Include(a => a.GerenteTosador)
                .FirstOrDefaultAsync(a => a.Id == id);

        public async Task<IEnumerable<Agendamento>> GetAllAsync() =>
            await _context.Agendamentos
                .Include(a => a.Pet)
                .Include(a => a.CriadoPor)
                .Include(a => a.Tosador)
                .Include(a => a.GerenteTosador)
                .ToListAsync();

        public async Task<IEnumerable<Agendamento>> GetByPetIdAsync(int petId) =>
            await _context.Agendamentos
                .Where(a => a.PetId == petId)
                .Include(a => a.Pet)
                .Include(a => a.CriadoPor)
                .ToListAsync();

        public async Task AddAsync(Agendamento agendamento)
        {
            await _context.Agendamentos.AddAsync(agendamento);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Agendamento agendamento)
        {
            _context.Agendamentos.Update(agendamento);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var agendamento = await _context.Agendamentos.FindAsync(id);
            if (agendamento != null)
            {
                _context.Agendamentos.Remove(agendamento);
                await _context.SaveChangesAsync();
            }
        }
    }
}
