using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class Inventario
{
    public long IdInventario { get; set; }

    public string NumeroInventario { get; set; } = null!;

    public int IdAlmacen { get; set; }

    public string TipoInventario { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public DateTime FechaInicio { get; set; }

    public DateTime? FechaCierre { get; set; }

    public DateTime? FechaAprobacion { get; set; }

    public string? Observacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public string? UsuarioCierre { get; set; }

    public string? UsuarioAprobacion { get; set; }

    public virtual Almacene IdAlmacenNavigation { get; set; } = null!;

    public virtual ICollection<InventarioDetalle> InventarioDetalles { get; set; } = new List<InventarioDetalle>();
}
