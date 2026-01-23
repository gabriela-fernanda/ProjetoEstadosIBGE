using MediatR;

namespace ProjetoEstadosIBGE.Application.Estados.Queries
{
    public class ListarEstadosQuery : IRequest<List<ListarEstadosResponse>>
    {
    }
}
