using System.Text;         
using System.Text.Json;
using REST_API.Model;

namespace REST_API.Services
{
    public class EventService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true 
        };

        string baseUrl = "https://69dfbfcf29c070e6597ad85a.mockapi.io/api/events";

        public EventService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<Events>> GetEvents()
        {
            var response = await _httpClient.GetStringAsync(baseUrl);
            return JsonSerializer.Deserialize<List<Events>>(response, _jsonOptions); // ✅
        }

        public async Task<bool> CreateEvent(Events newEvent)
        {
            var json = JsonSerializer.Serialize(newEvent, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(baseUrl, content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateEvent(string id, Events updatedEvent)
        {
            var json = JsonSerializer.Serialize(updatedEvent, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{baseUrl}/{id}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteEvent(string id)
        {
            var response = await _httpClient.DeleteAsync($"{baseUrl}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}