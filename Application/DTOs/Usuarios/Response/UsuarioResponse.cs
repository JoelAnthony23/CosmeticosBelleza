using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Usuarios.Response
{
    public class UsuarioResponse
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Apellido { get; set; }
        public string Email { get; set; } = string.Empty;
        public int? IdRol { get; set; }
        public string? Rol { get; set; }
        public bool? Estado { get; set; }
    }
}
