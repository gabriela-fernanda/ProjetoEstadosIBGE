using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoEstadosIBGE.Application.Estados.Service.Contracts
{
    // representa os dados que vêm da api do ibge
    public class EstadoFromIBGE
    {
        public int Id { get; init; }
        public string Nome { get; init; }
        public string Sigla { get; init; }
        public RegiaoFromIBGE Regiao { get; init; }
    }

    public class RegiaoFromIBGE
    {
        public int Id { get; init; }
        public string Nome { get; init; }
        public string Sigla { get; init; }
    }
}
