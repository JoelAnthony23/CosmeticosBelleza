using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class TrasladoDetalle
{
    public int IdDetalle { get; set; }

    public int IdTraslado { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual Traslado IdTrasladoNavigation { get; set; } = null!;
}
