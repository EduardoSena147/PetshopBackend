namespace PetshopBackend.DTOs
{
    public class UsuarioResponseDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string Papel { get; set; }
        public bool EmailVerificado { get; set; }
        public bool TelefoneVerificado { get; set; }
    }
}
