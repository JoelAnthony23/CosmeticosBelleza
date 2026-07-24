using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class Traslado
{
    public int IdTraslado { get; set; }

    public int IdAlmacenOrigen { get; set; }

    public int IdAlmacenDestino { get; set; }

    public int? IdUsuario { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaRecepcion { get; set; }

    public virtual Almacene IdAlmacenDestinoNavigation { get; set; } = null!;

    public virtual Almacene IdAlmacenOrigenNavigation { get; set; } = null!;

    public virtual ICollection<TrasladoDetalle> TrasladoDetalles { get; set; } = new List<TrasladoDetalle>();
}
