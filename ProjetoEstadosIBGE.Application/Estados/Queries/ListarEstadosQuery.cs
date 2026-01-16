using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoEstadosIBGE.Application.Estados.Queries
{
    public class ListarEstadosQuery : IRequest<List<ListarEstadosResponse>>
    {
    }
}
