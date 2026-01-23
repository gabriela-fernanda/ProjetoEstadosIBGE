using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using ProjetoEstadosIBGE.Application.Estados.Service;
using ProjetoEstadosIBGE.Application.Estados.Service.Contracts;
using ProjetoEstadosIBGE.Configuration.Redis;
using System.Text.Json;

namespace ProjetoEstadosIBGE.Infra.Services
{
    public class EstadosCacheService : IEstadosCacheService
    {
        private const string CacheKey = "ibge:estados";

        private readonly IDistributedCache _cache;

        private readonly DistributedCacheEntryOptions _options;
        public EstadosCacheService(IDistributedCache cache, IOptions<RedisCacheSettings> redisOptions)
        {
            _cache = cache;

            var config = redisOptions.Value;

            _options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(config.AbsoluteExpirationSeconds),
                SlidingExpiration = TimeSpan.FromSeconds(config.SlidingExpirationSeconds)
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
