using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class HistorialCambio
{
    public int IdHistorial { get; set; }

    public int? IdUsuario { get; set; }

    public string? TablaAfectada { get; set; }

    public int? IdRegistro { get; set; }

    public string? Accion { get; set; }

    public string? DatosAnteriores { get; set; }

    public string? DatosNuevos { get; set; }

    public DateTime? FechaCambio { get; set; }
}
