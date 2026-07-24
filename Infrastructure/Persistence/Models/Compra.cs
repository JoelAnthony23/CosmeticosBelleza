using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class Compra
{
    public int IdCompra { get; set; }

    public int IdProveedor { get; set; }

    public int? IdUsuario { get; set; }

    public DateOnly FechaCompra { get; set; }

    public decimal? CostoEnvio { get; set; }

    public decimal? Impuestos { get; set; }

    public decimal? Total { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual ICollection<CompraDetalle> CompraDetalles { get; set; } = new List<CompraDetalle>();

    public virtual Proveedore IdProveedorNavigation { get; set; } = null!;
}
