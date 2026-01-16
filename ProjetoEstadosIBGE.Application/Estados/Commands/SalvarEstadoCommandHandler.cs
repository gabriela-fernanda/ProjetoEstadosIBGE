using MediatR;
using ProjetoEstadosIBGE.Domain.Aggregates.Estados;
using ProjetoEstadosIBGE.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoEstadosIBGE.Application.Estados.Commands
{
    public class SalvarEstadoCommandHandler : IRequestHandler<SalvarEstadoCommand, Unit>
    {
        private readonly IUfWriteRepository _ufWriteRepository;

        public SalvarEstadoCommandHandler(IUfWriteRepository ufWriteRepository)
        {
            _ufWriteRepository = ufWriteRepository;
        }

        public async Task<Unit> Handle(SalvarEstadoCommand request, CancellationToken cancellationToken)
        {
            var regiao = new Regiao(request.Regiao.Id, request.Regiao.Sigla, request.Regiao.Nome);

            var uf = new Uf(request.Id, request.Sigla, request.Nome, regiao);

            await _ufWriteRepository.AdicionarUFAsync(uf);

            return Unit.Value;
        }
    }
}
