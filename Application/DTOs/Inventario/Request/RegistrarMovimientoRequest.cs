using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Inventario.Request
{
    public class RegistrarMovimientoRequest
    {
        public int IdAlmacen { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }

        public string TipoMovimiento { get; set; } = string.Empty;

        public string? DocumentoReferencia { get; set; }

        public int IdUsuario { get; set; } 
    }
}
