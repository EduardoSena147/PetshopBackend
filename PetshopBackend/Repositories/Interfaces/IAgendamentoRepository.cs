using PetshopBackend.Models;

namespace PetshopBackend.Repositories.Interfaces
{
    public interface IAgendamentoRepository
    {
        Task<Agendamento> GetByIdAsync(int id);
        Task<IEnumerable<Agendamento>> GetAllAsync();
        Task<IEnumerable<Agendamento>> GetByPetIdAsync(int petId);
        Task AddAsync(Agendamento agendamento);
        Task UpdateAsync(Agendamento agendamento);
        Task DeleteAsync(int id);
    }
}
