using Application.DTOs.Usuarios.Request;
using Application.DTOs.Usuarios.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IUsuariosService
    {
        Task<int> CrearUsuarioAsync(CrearUsuarioRequest request);
        Task ActualizarUsuarioAsync(int id, ActualizarUsuarioRequest request);
        Task<UsuarioResponse?> ObtenerUsuarioPorIdAsync(int id);
        Task<List<UsuarioResponse>> ListaUsuarioAsync();
    }
}
