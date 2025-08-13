namespace PetshopBackend.Models
{
    public class Agendamento
    {
        public int Id { get; set; }
        public string Tipo { get; set; } // Banho ou Tosa
        public DateTime DataHora { get; set; }
        public int PetId { get; set; }
        public Pet Pet { get; set; }
        public string Status { get; set; } // Agendado, Em andamento, Concluído, Cancelado
        public int CriadoPorId { get; set; }
        public Usuario CriadoPor { get; set; }
        public int? TosadorId { get; set; }
        public Usuario Tosador { get; set; }
        public int? GerenteTosadorId { get; set; }
        public Usuario GerenteTosador { get; set; }
    }
}
