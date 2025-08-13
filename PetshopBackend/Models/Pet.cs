namespace PetshopBackend.Models
{
    public class Pet
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Especie { get; set; }
        public string Raca { get; set; }
        public int Idade { get; set; }
        public int ClienteId { get; set; }
        public Usuario Cliente { get; set; }
    }
}
