using MediatR;
using ProjetoEstadosIBGE.Application.Estados.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoEstadosIBGE.Application.Estados.Queries
{
    public class ListarEstadosQueryHandler : IRequestHandler<ListarEstadosQuery, List<ListarEstadosResponse>>
    {
        private readonly IIBGEService _ibgeService;
        private readonly IEstadosCacheService _cache;

        public ListarEstadosQueryHandler(IIBGEService ibgeService, IEstadosCacheService cache)
        {
            _ibgeService = ibgeService;
            _cache = cache;
        }

        public async Task<List<ListarEstadosResponse>> Handle(ListarEstadosQuery request, CancellationToken cancellationToken)
        {
            var estadosCache = await _cache.ObterEstadosDoCacheAsync();
            if (estadosCache != null && estadosCache.Any())
            {
                Console.WriteLine("Dados carregados do cache.");
                return estadosCache.Select(e => new ListarEstadosResponse
                {
                    Id = e.Id,
                    Nome = e.Nome,
                    Sigla = e.Sigla,
                    Regiao = new ListarEstadosResponse.RegiaoResponse
                    {
                        Nome = e.Regiao.Nome,
                        Sigla = e.Regiao.Sigla
                    }
                }).ToList();
            }

            var estados = await _ibgeService.ObterEstadosAsync();

            await _cache.SalvarEstadosNoCacheAsync(estados);

            return estados.Select(e => new ListarEstadosResponse
            {
                Id = e.Id,
                Nome = e.Nome,
                Sigla = e.Sigla,
                Regiao = new ListarEstadosResponse.RegiaoResponse
                {
                    Nome = e.Regiao.Nome,
                    Sigla = e.Regiao.Sigla
                }
            }).ToList();
        }
    }
}
