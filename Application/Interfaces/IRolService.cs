using Application.DTOs.Roles.Request;
using Application.DTOs.Roles.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IRolService
    {
        Task<List<RolResponse>> ListarRolesAsync();
        Task<int> CrearRolAsync(CrearRolRequest request);
        Task<List<PermisoResponse>> ListarPermisosAsync();
        Task AsignarPermisosAsync(int idRol, AsignarPermisosRolRequest request);
        Task QuitarPermisoAsync(int idRol, AsignarPermisosRolRequest request);
        Task<List<PermisoResponse>> ListarPermisosPorRolAsync(int idRol);
        Task<int> CrearPermisoAsync(CrearPermisoRequest request);
    }
}
