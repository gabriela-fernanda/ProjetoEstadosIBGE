using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoEstadosIBGE.Application.Estados.Commands
{
    public class SalvarEstadoCommand : IRequest<Unit>
    {
        public int Id { get; init; }
        public string Nome { get; init; }
        public string Sigla { get; init; }
        public RegiaoModel Regiao { get; init; }

        public class RegiaoModel
        {
            public int Id { get; init; }
            public string Nome { get; init; }
            public string Sigla { get; init; }
        }
    }
}
