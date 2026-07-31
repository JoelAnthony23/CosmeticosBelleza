using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Inventario.Events
{
    public sealed record StockActualizadoDomainEvent(
      int IdAlmacen,
      long IdProducto,
      decimal CantidadAnterior,
      decimal CantidadActual,
      string TipoMovimiento);
}
