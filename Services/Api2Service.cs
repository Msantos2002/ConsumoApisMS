using System.Net.Http;

namespace ConsumoApisMS.Services
{
    public class Api2Service
    {
        private readonly HttpClient _httpClient;

        public Api2Service(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
        }

        public async Task<string> ObtenerDatosAsync(string pokemon)
        {
            var response = await _httpClient.GetAsync($"pokemon/{pokemon.ToLower()}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
