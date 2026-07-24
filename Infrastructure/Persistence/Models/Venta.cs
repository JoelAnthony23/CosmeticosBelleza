using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class Venta
{
    public int IdVenta { get; set; }

    public int? IdCliente { get; set; }

    public int IdTienda { get; set; }

    public int? IdUsuario { get; set; }

    public DateTime? FechaVenta { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? Igv { get; set; }

    public decimal? Total { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<Comprobante> Comprobantes { get; set; } = new List<Comprobante>();

    public virtual Cliente? IdClienteNavigation { get; set; }

    public virtual Tienda IdTiendaNavigation { get; set; } = null!;

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    public virtual ICollection<VentaDetalle> VentaDetalles { get; set; } = new List<VentaDetalle>();
}
