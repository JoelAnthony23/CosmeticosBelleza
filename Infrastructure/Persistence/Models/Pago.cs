using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class Pago
{
    public int IdPago { get; set; }

    public int IdVenta { get; set; }

    public string MetodoPago { get; set; } = null!;

    public decimal Monto { get; set; }

    public DateTime? FechaPago { get; set; }

    public virtual Venta IdVentaNavigation { get; set; } = null!;
}
