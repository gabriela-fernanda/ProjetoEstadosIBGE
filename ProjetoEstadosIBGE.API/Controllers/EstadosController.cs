using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetoEstadosIBGE.Application.Estados.Commands;
using ProjetoEstadosIBGE.Application.Estados.Queries;

namespace ProjetoEstadosIBGE.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstadosController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EstadosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<ListarEstadosResponse>>> Get()
        {
            var result = await _mediator.Send(new ListarEstadosQuery());
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SalvarEstadoCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
