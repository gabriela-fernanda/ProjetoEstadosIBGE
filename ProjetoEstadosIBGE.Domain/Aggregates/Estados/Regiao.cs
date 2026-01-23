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
