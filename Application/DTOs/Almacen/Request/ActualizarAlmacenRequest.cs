using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Almacen.Request
{
    public class ActualizarAlmacenRequest
    {
        public int IdTienda { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public string? Direccion { get; set; }

        public bool EsPrincipal { get; set; }

        public bool PermiteVenta { get; set; }

        public bool Estado { get; set; }
    }
}
