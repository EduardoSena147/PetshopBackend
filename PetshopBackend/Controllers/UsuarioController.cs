using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PetshopBackend.DTOs;
using PetshopBackend.Models;
using PetshopBackend.Services;

namespace PetshopBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioService _usuarioService;
        private readonly IMapper _mapper;

        public UsuarioController(UsuarioService usuarioService, IMapper mapper)
        {
            _usuarioService = usuarioService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var usuarios = await _usuarioService.ListarUsuariosAsync();
            var result = _mapper.Map<IEnumerable<UsuarioResponseDTO>>(usuarios);
            return Ok(result);

        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] UsuarioRequestDTO usuarioDTO)
        {
            var usuario = _mapper.Map<Usuario>(usuarioDTO);

            // Aqui você deve gerar hash da senha e códigos de verificação
            usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(usuarioDTO.Senha);

            var novoUsuario = await _usuarioService.CriarUsuarioAsync(usuario);
            var result = _mapper.Map<UsuarioResponseDTO>(novoUsuario);
            return CreatedAtAction(nameof(GetAll), new { id = novoUsuario.Id }, result);
        }
    }
}
