using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Usuarios.Request
{
    public class CrearUsuarioRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Apellido { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int IdRol { get; set; }
    }
}
