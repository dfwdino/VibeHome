using VibeHome.Application.Interfaces;
using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.Infrastructure.Services.GasTracker
{
    public class GasStationService : IGasStationService
    {
        private readonly IRepository<GasStation> _repo;

        public GasStationService(IRepository<GasStation> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<GasStation>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            return items.OrderBy(x => x.Name);
        }

        public Task<GasStation?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task AddAsync(GasStation item) => _repo.AddAsync(item);
        public Task UpdateAsync(GasStation item) => _repo.UpdateAsync(item);
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
