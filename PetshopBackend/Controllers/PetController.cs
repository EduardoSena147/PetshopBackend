using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PetshopBackend.DTOs;
using PetshopBackend.Models;
using PetshopBackend.Services;

namespace PetshopBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PetController : ControllerBase
    {
        private readonly PetService _petService;
        private readonly IMapper _mapper;

        public PetController(PetService petService, IMapper mapper)
        {
            _petService = petService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pets = await _petService.ListarPetsAsync();
            var result = _mapper.Map<IEnumerable<PetResponseDTO>>(pets);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] PetRequestDTO petDTO)
        {
            var pet = _mapper.Map<Pet>(petDTO);
            var novoPet = await _petService.CriarPetAsync(pet);
            var result = _mapper.Map<PetResponseDTO>(novoPet);
            return CreatedAtAction(nameof(GetAll), new { id = novoPet.Id }, result);
        }
    }
}
