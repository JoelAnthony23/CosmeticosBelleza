using Application.DTOs.Roles.Request;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace web.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolController : ControllerBase
    {
        private readonly IRolService _rolService;

        public RolController(IRolService rolService)
        {
            _rolService = rolService;
        }

        [HttpGet("ListarRoles")]
        public async Task<IActionResult> ListarRoles()
        {
            var roles = await _rolService.ListarRolesAsync();
            return Ok(roles);
        }

        [HttpPost("CrearRol")]
        public async Task<IActionResult> CrearRol(CrearRolRequest request)
        {
            try
            {
                var idRol = await _rolService.CrearRolAsync(request);

                return StatusCode(201, new
                {
                    success = true,
                    mensaje = "Rol creado correctamente",
                    idRol
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    mensaje = ex.Message
                });
            }
        }

        [HttpGet("ListarPermisos")]
        public async Task<IActionResult> ListarPermisos()
        {
            var permisos = await _rolService.ListarPermisosAsync();
            return Ok(permisos);
        }


        [HttpPost("{id}/permisos")]
        public async Task<IActionResult> AsignarPermisos(int id, AsignarPermisosRolRequest request)
        {
            try
            {
                await _rolService.AsignarPermisosAsync(id, request);

                return Ok(new
                {
                    success = true,
                    mensaje = "Permisos asignados correctamente"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    mensaje = ex.Message
                });
            }
        }

        [HttpDelete("{id}/permisos")]
        public async Task<IActionResult> QuitarPermisos(int id, AsignarPermisosRolRequest request)
        {
            try
            {
                await _rolService.QuitarPermisoAsync(id, request);

                return Ok(new
                {
                    success = true,
                    mensaje = "Permisos quitados correctamente"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    mensaje = ex.Message
                });
            }
        }

        [HttpGet("{id}/permisos")]
        public async Task<IActionResult> ListarPermisosPorRol(int id)
        {
            try
            {
                var permisos = await _rolService.ListarPermisosPorRolAsync(id);
                return Ok(permisos);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    mensaje = ex.Message
                });
            }
        }

        [HttpPost("CrearPermisoAsync")]
        public async Task<IActionResult> CrearPermisoAsync(CrearPermisoRequest request)
        {
            try
            {
                var idPermiso = await _rolService.CrearPermisoAsync(request);

                return StatusCode(201, new
                {
                    success = true,
                    mensaje = "Permiso creado correctamente",
                    idPermiso
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    mensaje = ex.Message
                });
            }
        }

    }
}
