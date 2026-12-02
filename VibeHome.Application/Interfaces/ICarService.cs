using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.Application.Interfaces
{
    public interface ICarService
    {
        Task<IEnumerable<Car>> GetAllAsync();
        Task<Car?> GetByIdAsync(int id);
        Task AddAsync(Car item);
        Task UpdateAsync(Car item);
        Task DeleteAsync(int id); // Soft delete
    }
}
