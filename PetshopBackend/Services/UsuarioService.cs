using PetshopBackend.Models;
using PetshopBackend.Repositories;
using PetshopBackend.Repositories.Interfaces;

namespace PetshopBackend.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        public UsuarioService(IUsuarioRepository usuarioRepository) => _usuarioRepository = usuarioRepository;

        public async Task<Usuario> CriarUsuarioAsync(Usuario usuario)
        {
            // Aqui pode gerar hash de senha, códigos de verificação
            await _usuarioRepository.AddAsync(usuario);
            return usuario;
        }

        public async Task<IEnumerable<Usuario>> ListarUsuariosAsync() =>
            await _usuarioRepository.GetAllAsync();
    }
}
