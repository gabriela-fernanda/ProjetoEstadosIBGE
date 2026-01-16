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

        public ListarEstadosQueryHandler(IIBGEService ibgeService)
        {
            _ibgeService = ibgeService;
        }

        public async Task<List<ListarEstadosResponse>> Handle(ListarEstadosQuery request, CancellationToken cancellationToken)
        {
            var estados = await _ibgeService.ObterEstadosAsync();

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
