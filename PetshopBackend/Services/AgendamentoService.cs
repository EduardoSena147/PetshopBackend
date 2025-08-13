using PetshopBackend.Models;
using PetshopBackend.Repositories;
using PetshopBackend.Repositories.Interfaces;

namespace PetshopBackend.Services
{
    public class AgendamentoService
    {
        private readonly IAgendamentoRepository _agendamentoRepository;
        public AgendamentoService(IAgendamentoRepository agendamentoRepository) => _agendamentoRepository = agendamentoRepository;

        public async Task<Agendamento> CriarAgendamentoAsync(Agendamento agendamento)
        {
            agendamento.Status = "Agendado";
            await _agendamentoRepository.AddAsync(agendamento);
            return agendamento;
        }

        public async Task<IEnumerable<Agendamento>> ListarAgendamentosAsync() =>
            await _agendamentoRepository.GetAllAsync();

        public async Task AtualizarAgendamentoAsync(Agendamento agendamento) =>
            await _agendamentoRepository.UpdateAsync(agendamento);

        public async Task DeletarAgendamentoAsync(int id) =>
            await _agendamentoRepository.DeleteAsync(id);
    }
}
