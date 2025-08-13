using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PetshopBackend.DTOs;
using PetshopBackend.Models;
using PetshopBackend.Services;

namespace PetshopBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgendamentoController : ControllerBase
    {
        private readonly AgendamentoService _agendamentoService;
        private readonly IMapper _mapper;

        public AgendamentoController(AgendamentoService agendamentoService, IMapper mapper)
        {
            _agendamentoService = agendamentoService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var agendamentos = await _agendamentoService.ListarAgendamentosAsync();
            var result = _mapper.Map<IEnumerable<AgendamentoResponseDTO>>(agendamentos);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] AgendamentoRequestDTO agendamentoDTO)
        {
            var agendamento = _mapper.Map<Agendamento>(agendamentoDTO);
            var novoAgendamento = await _agendamentoService.CriarAgendamentoAsync(agendamento);
            var result = _mapper.Map<AgendamentoResponseDTO>(novoAgendamento);
            return CreatedAtAction(nameof(GetAll), new { id = novoAgendamento.Id }, result);
        }
    }
}
