using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoEstadosIBGE.Domain.Aggregates.Estados
{
    public class Uf
    {
        public int Id { get; private set; }
        public string Sigla { get; private set; }
        public string Nome { get; private set; }
        public Regiao Regiao { get; private set; }

        public Uf(int id, string sigla, string nome, Regiao regiao)
        {
            Id = id;
            Sigla = sigla;
            Nome = nome;
            Regiao = regiao;
        }
    }
}
