using System;

namespace PetshopBackend.DTOs
{
    public class AgendamentoRequestDTO
    {
        public string Tipo { get; set; } // Banho ou Tosa
        public DateTime DataHora { get; set; }
        public int PetId { get; set; }
        public int CriadoPorId { get; set; }
        public int? TosadorId { get; set; }
        public int? GerenteTosadorId { get; set; }
    }
}
