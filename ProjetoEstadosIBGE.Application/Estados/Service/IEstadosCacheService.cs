using ProjetoEstadosIBGE.Application.Estados.Service.Contracts;

namespace ProjetoEstadosIBGE.Application.Estados.Service
{
    public interface IEstadosCacheService
    {
        Task<List<EstadoFromIBGE>?> ObterEstadosDoCacheAsync();
        Task SalvarEstadosNoCacheAsync(List<EstadoFromIBGE> estados);
    }
}
