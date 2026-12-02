using System.Net.Http.Json;
using VibeHome.Application.Interfaces;
using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.Infrastructure.HttpServices.GasTracker
{
    public class CarHttpService : ICarService
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint = "odata/GasCars";

        public CarHttpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<Car>> GetAllAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<ODataResponse<Car>>(_endpoint);
            return response?.Value ?? Enumerable.Empty<Car>();
        }

        public async Task<Car?> GetByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Car>($"{_endpoint}({id})");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task AddAsync(Car item)
        {
            var response = await _httpClient.PostAsJsonAsync(_endpoint, item, ApiJson.Options);
            response.EnsureSuccessStatusCode();

            // Hand the new id back so the caller can select the item right away.
            var created = await response.Content.ReadFromJsonAsync<Car>();
            item.CarId = created?.CarId ?? 0;
        }

        public async Task UpdateAsync(Car item)
        {
            var response = await _httpClient.PutAsJsonAsync($"{_endpoint}({item.CarId})", item, ApiJson.Options);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_endpoint}({id})");
            response.EnsureSuccessStatusCode();
        }

        private class ODataResponse<T>
        {
            public List<T> Value { get; set; } = new();
        }
    }
}
