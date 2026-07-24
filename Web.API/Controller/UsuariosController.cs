using Application.DTOs.Usuarios.Request;
using Application.DTOs.Usuarios.Response;
using Application.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace web.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuariosService _usuariosService;
        public UsuariosController(IUsuariosService usuariosService) {
            _usuariosService = usuariosService;
        }

        [HttpPost("CrearUsuario")]
      //  [Authorize]
        public async Task<IActionResult> CrearUsuario(CrearUsuarioRequest request)
        {
            try
            {
                var idUsuario = await _usuariosService.CrearUsuarioAsync(request);

                return Ok(new
                {
                    mensaje = "Usuario creado correctamente",
                    idUsuario
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
       // [Authorize]
        public async Task<IActionResult> ActualizarUsuario(int id, ActualizarUsuarioRequest request)
        {
            try
            {
                await _usuariosService.ActualizarUsuarioAsync(id, request);

                return Ok(new
                {
                    mensaje = "Usuario actualizado correctamente"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("{id}")]
       // [Authorize]
        public async Task<IActionResult> ObtenerUsuarioPorId(int id)
        {
            var usuario = await _usuariosService.ObtenerUsuarioPorIdAsync(id);

            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado" });

            return Ok(usuario);
        }

        [HttpGet("ListaUsuarioAsync")]
        // [Authorize]
        public async Task<IActionResult> ListaUsuarioAsync()
        {
            var usuarios = await _usuariosService.ListaUsuarioAsync();

            if (usuarios == null || !usuarios.Any())
                return NotFound(new { mensaje = "No se encontraron usuarios" });

            return Ok(usuarios);
        }
    }
}
