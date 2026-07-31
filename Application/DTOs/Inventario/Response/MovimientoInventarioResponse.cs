using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Inventario.Response
{
    public class MovimientoInventarioResponse
    {
        public int IdAlmacen { get; set; }
        public long IdProducto { get; set; }
        public int Cantidad { get; set; }

        public decimal StockAnterior { get; set; }
        public decimal StockActual { get; set; }

        public decimal Diferencia { get; set; }

        public string TipoMovimiento { get; set; } = string.Empty;
        public string? DocumentoReferencia { get; set; }
    }
}
