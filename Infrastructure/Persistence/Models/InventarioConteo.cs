using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class InventarioConteo
{
    public long IdConteo { get; set; }

    public long IdInventarioDetalle { get; set; }

    public int NumeroConteo { get; set; }

    public decimal CantidadContada { get; set; }

    public string UsuarioConteo { get; set; } = null!;

    public DateTime FechaConteo { get; set; }

    public string? Observacion { get; set; }

    public virtual InventarioDetalle IdInventarioDetalleNavigation { get; set; } = null!;
}
