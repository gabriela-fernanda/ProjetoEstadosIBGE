using Microsoft.Extensions.Caching.Distributed;
using ProjetoEstadosIBGE.Application.Estados.Service;
using ProjetoEstadosIBGE.Application.Estados.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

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
