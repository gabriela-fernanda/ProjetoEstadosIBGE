using ProjetoEstadosIBGE.Application.Estados.Service;
using ProjetoEstadosIBGE.Application.Estados.Service.Contracts;
using System.Text.Json;

namespace ProjetoEstadosIBGE.Infra.Services
{
    public class IBGEService : IIBGEService
    {
        private readonly HttpClient _httpClient;

        private readonly JsonSerializerOptions _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        public IBGEService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<EstadoFromIBGE>> ObterEstadosAsync()
        {
            var response = await _httpClient.GetStringAsync("estados");
            
            var dtos = JsonSerializer.Deserialize<List<EstadoFromIBGE>>(response, _options) ?? 
                new List<EstadoFromIBGE>(); 
            return dtos;
        }
    }
}
