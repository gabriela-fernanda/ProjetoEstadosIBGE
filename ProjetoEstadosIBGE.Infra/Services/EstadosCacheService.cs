using Microsoft.Extensions.Caching.Distributed;
using ProjetoEstadosIBGE.Application.Estados.Service;
using ProjetoEstadosIBGE.Application.Estados.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProjetoEstadosIBGE.Infra.Services
{
    public class EstadosCacheService : IEstadosCacheService
    {
        private const string CacheKey = "ibge:estados";

        private readonly IDistributedCache _cache;

        private readonly DistributedCacheEntryOptions _options;
        public EstadosCacheService(IDistributedCache cache)
        {
            _cache = cache;
            _options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(3600),
                SlidingExpiration = TimeSpan.FromSeconds(1200)
            };
        }

        public async Task<List<EstadoFromIBGE>?> ObterEstadosDoCacheAsync()
        {
            var dados = await _cache.GetStringAsync(CacheKey);
            if (string.IsNullOrWhiteSpace(dados))
                return null;

            return JsonSerializer.Deserialize<List<EstadoFromIBGE>>(dados,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task SalvarEstadosNoCacheAsync(List<EstadoFromIBGE> estados)
        {
            var dados = JsonSerializer.Serialize(estados);
            await _cache.SetStringAsync(CacheKey, dados, _options);
        }
    }
}
