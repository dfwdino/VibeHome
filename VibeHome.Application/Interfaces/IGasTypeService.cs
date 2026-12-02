using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.Application.Interfaces
{
    public interface IGasTypeService
    {
        Task<IEnumerable<GasType>> GetAllAsync();
        Task<GasType?> GetByIdAsync(int id);
        Task AddAsync(GasType item);
        Task UpdateAsync(GasType item);
        Task DeleteAsync(int id); // Soft delete
    }
}
