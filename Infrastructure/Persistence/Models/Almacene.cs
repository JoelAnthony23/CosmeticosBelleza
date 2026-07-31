using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class Almacene
{
    public int IdAlmacen { get; set; }

    public int IdTienda { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Tipo { get; set; }

    public bool? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public string? Codigo { get; set; }

    public string? Descripcion { get; set; }

    public string? Direccion { get; set; }

    public bool? EsPrincipal { get; set; }

    public bool? PermiteVenta { get; set; }

    public int? IdUsuarioCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public string? Abreviatura { get; set; }

    public virtual Tienda IdTiendaNavigation { get; set; } = null!;

    public virtual Usuario? IdUsuarioCreacionNavigation { get; set; }

    public virtual ICollection<Inventario> Inventarios { get; set; } = new List<Inventario>();

    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();

    public virtual ICollection<StockAlmacen> StockAlmacens { get; set; } = new List<StockAlmacen>();

    public virtual ICollection<Traslado> TrasladoIdAlmacenDestinoNavigations { get; set; } = new List<Traslado>();

    public virtual ICollection<Traslado> TrasladoIdAlmacenOrigenNavigations { get; set; } = new List<Traslado>();
}
