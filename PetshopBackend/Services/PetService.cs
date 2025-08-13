using PetshopBackend.Models;
using PetshopBackend.Repositories;
using PetshopBackend.Repositories.Interfaces;

namespace PetshopBackend.Services
{
    public class PetService
    {
        private readonly IPetRepository _petRepository;
        public PetService(IPetRepository petRepository) => _petRepository = petRepository;

        public async Task<Pet> CriarPetAsync(Pet pet)
        {
            await _petRepository.AddAsync(pet);
            return pet;
        }

        public async Task<IEnumerable<Pet>> ListarPetsAsync() =>
            await _petRepository.GetAllAsync();

        public async Task AtualizarPetAsync(Pet pet) =>
            await _petRepository.UpdateAsync(pet);

        public async Task DeletarPetAsync(int id) =>
            await _petRepository.DeleteAsync(id);
    }
}
