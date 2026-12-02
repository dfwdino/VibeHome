using VibeHome.Application.Interfaces;
using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.Infrastructure.Services.GasTracker
{
    public class CarService : ICarService
    {
        private readonly IRepository<Car> _repo;

        public CarService(IRepository<Car> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Car>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            return items.OrderBy(x => x.Name);
        }

        public Task<Car?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task AddAsync(Car item) => _repo.AddAsync(item);
        public Task UpdateAsync(Car item) => _repo.UpdateAsync(item);
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
