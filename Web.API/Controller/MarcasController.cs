using Application.DTOs.Marca.Request;
using Application.DTOs.Usuarios.Request;
using Application.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace web.API.Controller
{
    [ApiController]
    [Route("api/Marcas")]
    public class MarcasController : ControllerBase
    {

        private readonly IMarcaService _marcaService;
        public MarcasController(IMarcaService marcaService)
        {
            _marcaService = marcaService;
        }

        [HttpPost("CrearMarcaAsync")]
        //  [Authorize]
        public async Task<IActionResult> CrearMarcaAsync(MarcaRequest request)
        {
            try
            {
                var idMarca = await _marcaService.CrearMarcaAsync(request);

                return Ok(new
                {
                    mensaje = "Marca creado correctamente",
                    idMarca
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        // [Authorize]
        public async Task<IActionResult> ActualizarMarcaAsync(int id, MarcaRequest request)
        {
            try
            {
                await _marcaService.ActualizarMarcaAsync(id, request);

                return Ok(new
                {
                    mensaje = "Marca actualizado correctamente"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("{id}")]
        // [Authorize]
        public async Task<IActionResult> ObtenerMarcaorId(int id)
        {
            var marca = await _marcaService.ObtenerMarcaPorIdAsync(id);

            if (marca == null)
                return NotFound(new { mensaje = "Usuario no encontrado" });

            return Ok(marca);
        }

        [HttpGet("ListaMarcaAsync")]
        // [Authorize]
        public async Task<IActionResult> ListaMarcaAsync()
        {
            var usuarios = await _marcaService.ListaMarcaAsync();

            if (usuarios == null || !usuarios.Any())
                return NotFound(new { mensaje = "No se encontraron marca" });

            return Ok(usuarios);
        }
    }
}
