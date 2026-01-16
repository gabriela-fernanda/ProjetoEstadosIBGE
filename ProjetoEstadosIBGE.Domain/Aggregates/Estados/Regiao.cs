using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoEstadosIBGE.Domain.Aggregates.Estados
{
    public class Regiao
    {
        public int Id { get; private set; }
        public string Sigla { get; private set; }
        public string Nome { get; private set; }

        public Regiao(int id, string sigla, string nome)
        {
            Id = id;
            Sigla = sigla;
            Nome = nome;
        }
    }
}
