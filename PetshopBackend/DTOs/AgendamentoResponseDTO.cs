using System;

namespace PetshopBackend.DTOs
{
    public class AgendamentoResponseDTO
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public DateTime DataHora { get; set; }
        public string Status { get; set; }
        public int PetId { get; set; }
        public string NomePet { get; set; }
        public int CriadoPorId { get; set; }
        public string NomeCriador { get; set; }
        public int? TosadorId { get; set; }
        public string NomeTosador { get; set; }
        public int? GerenteTosadorId { get; set; }
        public string NomeGerenteTosador { get; set; }
    }
}
