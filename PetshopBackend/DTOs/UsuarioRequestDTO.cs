namespace PetshopBackend.DTOs
{
    public class UsuarioRequestDTO
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string Senha { get; set; }  // Senha em texto, será transformada em hash no service
        public int PapelId { get; set; }
    }
}
