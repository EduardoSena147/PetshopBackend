namespace PetshopBackend.DTOs
{
    public class PetRequestDTO
    {
        public string Nome { get; set; }
        public string Especie { get; set; }
        public string Raca { get; set; }
        public int Idade { get; set; }
        public int ClienteId { get; set; }
    }
}
