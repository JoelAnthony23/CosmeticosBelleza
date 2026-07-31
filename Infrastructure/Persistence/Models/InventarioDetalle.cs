using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class InventarioDetalle
{
    public long IdInventarioDetalle { get; set; }

    public long IdInventario { get; set; }

    public int IdProducto { get; set; }

    public decimal StockSistema { get; set; }

    public decimal? CantidadFinal { get; set; }

    public decimal? Diferencia { get; set; }

    public string Estado { get; set; } = null!;

    public virtual Inventario IdInventarioNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual ICollection<InventarioConteo> InventarioConteos { get; set; } = new List<InventarioConteo>();
}
