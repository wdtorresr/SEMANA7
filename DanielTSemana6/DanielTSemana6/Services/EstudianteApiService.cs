using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using DanielTSemana6.Models;
using System;

namespace DanielTSemana6.Services
{
    public class EstudianteApiService
    {
        private readonly HttpClient _httpClient;

        // ⚠️ CAMBIA ESTA URL
        private const string BaseUrl = "http://192.168.100.3/wsestudiante/post.php";

        public EstudianteApiService()
        {
            _httpClient = new HttpClient();
        }

        // LISTAR
        public async Task<List<Estudiante>> GetEstudiantesAsync()
        {
            var response = await _httpClient.GetAsync(BaseUrl);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var lista = JsonConvert.DeserializeObject<List<Estudiante>>(json);

            return lista ?? new List<Estudiante>();
        }

        // CREAR
        public async Task<bool> CreateEstudianteAsync(Estudiante est)
        {
            var form = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("nombre", est.nombre),
                new KeyValuePair<string, string>("apellido", est.apellido),
                new KeyValuePair<string, string>("edad", est.edad.ToString())
            });

            var response = await _httpClient.PostAsync(BaseUrl, form);
            return response.IsSuccessStatusCode;
        }

        // ACTUALIZAR
        public async Task<bool> UpdateEstudianteAsync(Estudiante est)
        {
            // Asumimos que el PHP espera ?codigo=XX para el UPDATE
            var url = $"{BaseUrl}?codigo={est.codigo}";

            var form = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("nombre", est.nombre),
                new KeyValuePair<string, string>("apellido", est.apellido),
                new KeyValuePair<string, string>("edad", est.edad.ToString())
            });

            var request = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = form
            };

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        // ELIMINAR
        public async Task<bool> DeleteEstudianteAsync(int codigo)
        {
            var url = $"{BaseUrl}?codigo={codigo}";
            var response = await _httpClient.DeleteAsync(url);
            return response.IsSuccessStatusCode;
        }
    }
}
