using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.Application.Interfaces
{
    public interface IGasEntryService
    {
        Task<IEnumerable<GasEntry>> GetAllAsync();
        Task<GasEntry?> GetByIdAsync(int id);
        Task AddAsync(GasEntry item);
        Task UpdateAsync(GasEntry item);
        Task DeleteAsync(int id); // Soft delete
    }
}
