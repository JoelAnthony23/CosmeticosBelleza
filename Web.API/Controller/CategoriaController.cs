using Application.DTOs.Categoria.Request;
using Application.DTOs.Marca.Request;
using Application.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace web.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;
        public CategoriaController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpPost("CrearCategoriaAsync")]
        //  [Authorize]
        public async Task<IActionResult> CrearCategoriaAsync(CategoriaRequest request)
        {
            try
            {
                var idCategoria = await _categoriaService.CrearCategoriaAsync(request);

                return Ok(new
                {
                    mensaje = "Categoria creado correctamente",
                    idCategoria
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        // [Authorize]
        public async Task<IActionResult> ActualizarCategoriaAsync(int id, CategoriaRequest request)
        {
            try
            {
                await _categoriaService.ActualizarCategoriaAsync(id, request);

                return Ok(new
                {
                    mensaje = "Categoria actualizado correctamente"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("{id}")]
        // [Authorize]
        public async Task<IActionResult> ObtenerCategoriaporId(int id)
        {
            var categoria = await _categoriaService.ObtenerCategoriaPorIdAsync(id);

            if (categoria == null)
                return NotFound(new { mensaje = "Categoria no encontrado" });

            return Ok(categoria);
        }

        [HttpGet("ListaCategoriaAsync")]
        // [Authorize]
        public async Task<IActionResult> ListaCategoriaAsync()
        {
            var categoria = await _categoriaService.ListaCategoriaAsync();

            if (categoria == null || !categoria.Any())
                return NotFound(new { mensaje = "No se encontraron Categoria" });

            return Ok(categoria);
        }

    }
}
