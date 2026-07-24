using Application.DTOs.Categoria.Request;
using Application.DTOs.Producto.ProductoRequest;
using Application.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace web.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService _productoService;
        public ProductoController(IProductoService productoService)
        {
            _productoService = productoService;
        }

        [HttpPost("CrearProductoAsync")]
        //  [Authorize]
        public async Task<IActionResult> CrearProductoAsync(ProductoRequest request)
        {
            try
            {
                var idProducto = await _productoService.CrearProductoAsync(request);

                return Ok(new
                {
                    mensaje = "Producto creado correctamente",
                    idProducto
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        // [Authorize]
        public async Task<IActionResult> ActualizarProductoAsync(int id, ProductoRequest request)
        {
            try
            {
                await _productoService.ActualizarProductoAsync(id, request);

                return Ok(new
                {
                    mensaje = "Producto actualizado correctamente"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("{id}")]
        // [Authorize]
        public async Task<IActionResult> ObtenerProductoporId(int id)
        {
            var producto = await _productoService.ObtenerProductoPorIdAsync(id);

            if (producto == null)
                return NotFound(new { mensaje = "Producto no encontrado" });

            return Ok(producto);
        }

        [HttpGet("ListaProductoAsync")]
        // [Authorize]
        public async Task<IActionResult> ListaProductoAsync()
        {
            var producto = await _productoService.ListaProductoAsync();

            if (producto == null || !producto.Any())
                return NotFound(new { mensaje = "No se encontraron Producto" });

            return Ok(producto);
        }

    }
}
