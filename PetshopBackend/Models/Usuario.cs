namespace PetshopBackend.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string SenhaHash { get; set; }
        public bool EmailVerificado { get; set; }
        public bool TelefoneVerificado { get; set; }
        public string CodigoVerificacaoEmail { get; set; }
        public string CodigoVerificacaoSms { get; set; }
        public int PapelId { get; set; }
        public Papel Papel { get; set; }
    }
}
