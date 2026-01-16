using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoEstadosIBGE.Application.Estados.Queries
{
    // dto que é a resposta da query listarestadosquery
    public class ListarEstadosResponse
    {
        public int Id { get; init; }
        public string Nome { get; init; }
        public string Sigla { get; init; }
        public RegiaoResponse Regiao { get; init; }

        public class RegiaoResponse
        {
            public string Nome { get; init; }
            public string Sigla { get; init; }
        }
    }
}
