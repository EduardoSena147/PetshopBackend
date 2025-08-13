using PetshopBackend.Models;

namespace PetshopBackend.Repositories.Interfaces
{
    public interface IPetRepository
    {
        Task<Pet> GetByIdAsync(int id);
        Task<IEnumerable<Pet>> GetAllAsync();
        Task AddAsync(Pet pet);
        Task UpdateAsync(Pet pet);
        Task DeleteAsync(int id);
    }
}
