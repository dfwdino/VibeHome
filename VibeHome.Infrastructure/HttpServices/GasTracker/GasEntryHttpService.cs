using System.Net.Http.Json;
using VibeHome.Application.Interfaces;
using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.Infrastructure.HttpServices.GasTracker
{
    public class GasEntryHttpService : IGasEntryService
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint = "odata/GasEntries";

        public GasEntryHttpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<GasEntry>> GetAllAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<ODataResponse<GasEntry>>(_endpoint);
            return response?.Value ?? Enumerable.Empty<GasEntry>();
        }

        public async Task<GasEntry?> GetByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<GasEntry>($"{_endpoint}({id})");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task AddAsync(GasEntry item)
        {
            var response = await _httpClient.PostAsJsonAsync(_endpoint, item, ApiJson.Options);
            response.EnsureSuccessStatusCode();

            // Hand the new id back so the caller can select the item right away.
            var created = await response.Content.ReadFromJsonAsync<GasEntry>();
            item.GasEntryId = created?.GasEntryId ?? 0;
        }

        public async Task UpdateAsync(GasEntry item)
        {
            var response = await _httpClient.PutAsJsonAsync($"{_endpoint}({item.GasEntryId})", item, ApiJson.Options);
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
