using ConsumoAPI.Models;
using System.Text;
using Newtonsoft.Json;

namespace ConsumoAPI.Services
{
    internal class ApiService
    {
        private readonly HttpClient _client = new HttpClient();
        private const string BaseUrl = "http://localhost:5199/contactos";

        // GET - Obtener todos los contactos
        public async Task<List<Contacto>> ObtenerUsuariosAsync()
        {
            var response = await _client.GetAsync(BaseUrl);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Contacto>>(json) ?? new List<Contacto>();
            }
            return new List<Contacto>();
        }

        // GET - Obtener un contacto por ID
        public async Task<Contacto?> ObtenerContactoPorIdAsync(int id)
        {
            var response = await _client.GetAsync($"{BaseUrl}/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Contacto>(json);
            }
            return null;
        }

        // POST - Crear un contacto
        public async Task<bool> CrearContactoAsync(Contacto contacto)
        {
            var json = JsonConvert.SerializeObject(contacto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync(BaseUrl, content);
            return response.IsSuccessStatusCode;
        }

        // PUT - Actualizar un contacto
        public async Task<bool> ActualizarContactoAsync(int id, Contacto contacto)
        {
            var json = JsonConvert.SerializeObject(contacto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _client.PutAsync($"{BaseUrl}/{id}", content);
            return response.IsSuccessStatusCode;
        }

        // DELETE - Eliminar un contacto
        public async Task<bool> EliminarContactoAsync(int id)
        {
            var response = await _client.DeleteAsync($"{BaseUrl}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}