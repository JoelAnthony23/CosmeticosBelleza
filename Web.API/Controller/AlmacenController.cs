using Application.DTOs.Almacen.Request;
using Application.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace web.API.Controller
{

    [ApiController]
    [Route("api/[controller]")]
    public class AlmacenController : ControllerBase
    {
        private readonly IAlmacenService _almacenService;
        public AlmacenController(IAlmacenService almacenService)
        {
            _almacenService = almacenService;
        }


        [HttpGet("ListaAlmacenAsync")]
        // [Authorize]
        public async Task<IActionResult> ListaAlmacenAsync(CancellationToken cancellationToken = default)
        {
            var almacen = await _almacenService.ListarAsync(cancellationToken);

            if (almacen == null || almacen.Count == 0)
                return NotFound(new { mensaje = "No se encontraron Almacen" });

            return Ok(almacen);
        }


        [HttpGet("ObtenerAlmacen/{idAlmacen:int:min(1)}")]
        public async Task<IActionResult> ObtenerPorId(int idAlmacen, CancellationToken cancellationToken)
        {
            var resultado = await _almacenService.ObtenerDetallePorIdAsync(idAlmacen, cancellationToken);

            if (resultado is null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "El almacén no existe."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Almacén obtenido correctamente.",
                data = resultado
            });
        }

        [HttpPost("CrearAlmacen")]
        public async Task<IActionResult> Crear([FromBody] CrearAlmacenRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var resultado = await _almacenService.CrearAsync(request, cancellationToken);

                return CreatedAtAction(nameof(ObtenerPorId),
                    new
                    {
                        idAlmacen = resultado.IdAlmacen
                    },
                    new
                    {
                        success = true,
                        message = "Almacén creado correctamente.",
                        data = resultado
                    }
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPut("ActualizarAlmacen/{idAlmacen:int:min(1)}")]
        public async Task<IActionResult> Actualizar(int idAlmacen, [FromBody] ActualizarAlmacenRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var actualizado = await _almacenService.ActualizarAsync(idAlmacen, request, cancellationToken);
                if (!actualizado)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "El almacén no existe."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Almacén actualizado correctamente."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPatch("CambiarEstadoAlmacen/{idAlmacen:int:min(1)}")]
        public async Task<IActionResult> CambiarEstado(int idAlmacen, [FromBody] CambiarEstadoAlmacenRequest request, CancellationToken cancellationToken)
        {
            var actualizado =
                await _almacenService.CambiarEstadoAsync(idAlmacen, request.Estado, cancellationToken);

            if (!actualizado)
            {
                return NotFound(new
                {
                    success = false,
                    message = "El almacén no existe."
                });
            }

            return Ok(new
            {
                success = true,
                message = request.Estado
                    ? "Almacén activado correctamente."
                    : "Almacén desactivado correctamente."
            });
        }

    }
}
