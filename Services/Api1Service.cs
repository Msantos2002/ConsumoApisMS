using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

namespace ConsumoApisMS.Services
{
    public class Api1Service
    {
        private readonly HttpClient _http;

        public Api1Service(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
        }

        public async Task<string> ObtenerDatosAsync()
        {
            var json = await _http.GetStringAsync("posts/1");

            using var doc = JsonDocument.Parse(json);
            var title = doc.RootElement.GetProperty("title").GetString();
            var body = doc.RootElement.GetProperty("body").GetString();

            return $"📌 POST\n\n📝 Título:\n{title}\n\n📄 Contenido:\n{body}";
        }
    }
}
