using ProjetoEstadosIBGE.Domain.Aggregates.Estados;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoEstadosIBGE.Domain.Interfaces
{
    // interface para salvar uf no banco, ela fica no domain para o dominio não depender de infra
    public interface IUfWriteRepository
    {
        Task AdicionarUFAsync(Uf uf);
    }
}
