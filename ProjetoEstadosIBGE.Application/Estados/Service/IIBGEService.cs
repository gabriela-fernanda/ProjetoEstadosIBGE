using ProjetoEstadosIBGE.Application.Estados.Service.Contracts;

namespace ProjetoEstadosIBGE.Application.Estados.Service
{
    public interface IIBGEService
    {
        Task<List<EstadoFromIBGE>> ObterEstadosAsync();
    }
}
