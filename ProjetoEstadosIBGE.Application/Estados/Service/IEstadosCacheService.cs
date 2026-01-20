using ProjetoEstadosIBGE.Application.Estados.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoEstadosIBGE.Application.Estados.Service
{
    public interface IEstadosCacheService
    {
        Task<List<EstadoFromIBGE>?> ObterEstadosDoCacheAsync();
        Task SalvarEstadosNoCacheAsync(List<EstadoFromIBGE> estados);
    }
}
