using ProjetoEstadosIBGE.Domain.Aggregates.Estados;

namespace ProjetoEstadosIBGE.Domain.Interfaces
{
    // interface para salvar uf no banco, ela fica no domain para o dominio não depender de infra
    public interface IUfWriteRepository
    {
        Task AdicionarUFAsync(Uf uf);
    }
}
