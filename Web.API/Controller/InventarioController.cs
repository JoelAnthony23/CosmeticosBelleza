using Application.Interfaces;
using Application.Inventario.Commands.RegistrarMovimiento;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace web.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventarioController : ControllerBase
    {
        //private readonly IInventarioService _inventarioService;
        private readonly ISender _sender;

        public InventarioController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost("registrar-movimiento")]
        public async Task<IActionResult> RegistrarMovimiento(
         [FromBody] RegistrarMovimientoCommand command,
         CancellationToken cancellationToken)
        {
            await _sender.Send(command, cancellationToken);

            return Ok(new
            {
                mensaje = "Movimiento registrado correctamente."
            });
        }
    }
}
