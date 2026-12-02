using VibeHome.Application.Interfaces;
using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.Infrastructure.Services.GasTracker
{
    public class GasEntryService : IGasEntryService
    {
        private readonly IRepository<GasEntry> _repo;

        public GasEntryService(IRepository<GasEntry> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<GasEntry>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            return items.OrderByDescending(x => x.EntryDate).ThenByDescending(x => x.Odometer);
        }

        public Task<GasEntry?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task AddAsync(GasEntry item) => _repo.AddAsync(item);
        public Task UpdateAsync(GasEntry item) => _repo.UpdateAsync(item);
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
