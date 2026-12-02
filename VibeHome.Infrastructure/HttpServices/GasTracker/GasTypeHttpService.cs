using System.Net.Http.Json;
using VibeHome.Application.Interfaces;
using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.Infrastructure.HttpServices.GasTracker
{
    public class GasTypeHttpService : IGasTypeService
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint = "odata/GasTypes";

        public GasTypeHttpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<GasType>> GetAllAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<ODataResponse<GasType>>(_endpoint);
            return response?.Value ?? Enumerable.Empty<GasType>();
        }

        public async Task<GasType?> GetByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<GasType>($"{_endpoint}({id})");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task AddAsync(GasType item)
        {
            var response = await _httpClient.PostAsJsonAsync(_endpoint, item, ApiJson.Options);
            response.EnsureSuccessStatusCode();

            // Hand the new id back so the caller can select the item right away.
            var created = await response.Content.ReadFromJsonAsync<GasType>();
            item.GasTypeId = created?.GasTypeId ?? 0;
        }

        public async Task UpdateAsync(GasType item)
        {
            var response = await _httpClient.PutAsJsonAsync($"{_endpoint}({item.GasTypeId})", item, ApiJson.Options);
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
