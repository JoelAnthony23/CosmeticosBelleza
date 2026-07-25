using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Almacen.Response
{
    public class AlmacenResponse
    {
        public int IdAlmacen { get; set; }

        public int IdTienda { get; set; }

        public string Codigo { get; set; } = string.Empty;

        public string Abreviatura { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public string? Direccion { get; set; }

        public bool EsPrincipal { get; set; }

        public bool PermiteVenta { get; set; }

        public bool Estado { get; set; }
        public int? IdUsuarioCreacion { get; set; }

        public DateTime? FechaCreacion { get; set; }

        public string Tienda { get; set; } = string.Empty;
        public DateTime? FechaActualizacion { get; set; }
    }
}
