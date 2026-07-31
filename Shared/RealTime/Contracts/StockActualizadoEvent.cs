using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.RealTime.Contracts
{
    public class StockActualizadoEvent
    {
        public int IdAlmacen { get; init; }

        public long IdProducto { get; init; }

        public decimal CantidadAnterior { get; init; }

        public decimal CantidadActual { get; init; }

        public decimal Diferencia { get; init; }

        public string TipoMovimiento { get; init; } = string.Empty;

        public string? DocumentoReferencia { get; init; }

        public DateTimeOffset FechaActualizacion { get; init; }
            = DateTimeOffset.UtcNow;
    }
}
