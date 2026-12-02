using System.Net.Http.Json;
using VibeHome.Application.Interfaces;
using VibeHome.Domain.Entities.Recipes;


namespace VibeHome.Infrastructure.HttpServices.Recipes
{
    public class RecipeHttpService : IRecipeService
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint = "odata/Recipes";

        public RecipeHttpService(HttpClient httpClient) { _httpClient = httpClient; }

        public async Task<IEnumerable<Recipe>> GetAllAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<ODataResponse<Recipe>>(_endpoint);
            return response?.Value ?? Enumerable.Empty<Recipe>();
        }

        public async Task<Recipe?> GetByIdAsync(int id)
        {
            try { return await _httpClient.GetFromJsonAsync<Recipe>($"{_endpoint}({id})"); }
            catch (HttpRequestException) { return null; }
        }

        public async Task<Recipe> AddAndGetAsync(Recipe recipe)
        {
            recipe.CreatedAt = DateTime.Now;
            recipe.ModifiedAt = DateTime.Now;
            var response = await _httpClient.PostAsJsonAsync(_endpoint, recipe, ApiJson.Options);
            response.EnsureSuccessStatusCode();
            var created = await response.Content.ReadFromJsonAsync<Recipe>();
            return created ?? recipe;
        }

        public async Task AddAsync(Recipe recipe)
        {
            recipe.CreatedAt = DateTime.Now;
            recipe.ModifiedAt = DateTime.Now;
            var response = await _httpClient.PostAsJsonAsync(_endpoint, recipe, ApiJson.Options);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateAsync(Recipe recipe)
        {
            recipe.ModifiedAt = DateTime.Now;
            recipe.CreatedAt = DateTime.SpecifyKind(recipe.CreatedAt, DateTimeKind.Local);

            // Clear nav props — managed separately, not via this endpoint
            recipe.RecipeIngredients = new List<RecipeIngredient>();
            recipe.RecipeInstructions = new List<RecipeInstruction>();
            recipe.RecipeFavorites = new List<RecipeFavorite>();

            var response = await _httpClient.PutAsJsonAsync($"{_endpoint}({recipe.RecipeId})", recipe, ApiJson.Options);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_endpoint}({id})");
            response.EnsureSuccessStatusCode();
        }

        private class ODataResponse<T> { public List<T> Value { get; set; } = new(); }
    }
}
