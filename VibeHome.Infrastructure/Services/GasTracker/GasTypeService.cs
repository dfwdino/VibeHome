using VibeHome.Application.Interfaces;
using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.Infrastructure.Services.GasTracker
{
    public class GasTypeService : IGasTypeService
    {
        private readonly IRepository<GasType> _repo;

        public GasTypeService(IRepository<GasType> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<GasType>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            return items.OrderBy(x => x.Name);
        }

        public Task<GasType?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task AddAsync(GasType item) => _repo.AddAsync(item);
        public Task UpdateAsync(GasType item) => _repo.UpdateAsync(item);
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
