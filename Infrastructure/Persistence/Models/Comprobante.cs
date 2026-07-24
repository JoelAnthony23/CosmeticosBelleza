using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class Comprobante
{
    public int IdComprobante { get; set; }

    public int IdVenta { get; set; }

    public string TipoComprobante { get; set; } = null!;

    public string? Serie { get; set; }

    public string? Numero { get; set; }

    public string? EstadoSunat { get; set; }

    public DateTime? FechaEmision { get; set; }

    public virtual Venta IdVentaNavigation { get; set; } = null!;
}
