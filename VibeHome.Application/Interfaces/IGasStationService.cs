using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.Application.Interfaces
{
    public interface IGasStationService
    {
        Task<IEnumerable<GasStation>> GetAllAsync();
        Task<GasStation?> GetByIdAsync(int id);
        Task AddAsync(GasStation item);
        Task UpdateAsync(GasStation item);
        Task DeleteAsync(int id); // Soft delete
    }
}
