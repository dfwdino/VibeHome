using System.Net.Http.Json;
using VibeHome.Application.Interfaces;
using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.Infrastructure.HttpServices.GasTracker
{
    public class GasStationHttpService : IGasStationService
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint = "odata/GasStations";

        public GasStationHttpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<GasStation>> GetAllAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<ODataResponse<GasStation>>(_endpoint);
            return response?.Value ?? Enumerable.Empty<GasStation>();
        }

        public async Task<GasStation?> GetByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<GasStation>($"{_endpoint}({id})");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task AddAsync(GasStation item)
        {
            var response = await _httpClient.PostAsJsonAsync(_endpoint, item, ApiJson.Options);
            response.EnsureSuccessStatusCode();

            // Hand the new id back so the caller can select the item right away.
            var created = await response.Content.ReadFromJsonAsync<GasStation>();
            item.GasStationId = created?.GasStationId ?? 0;
        }

        public async Task UpdateAsync(GasStation item)
        {
            var response = await _httpClient.PutAsJsonAsync($"{_endpoint}({item.GasStationId})", item, ApiJson.Options);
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
