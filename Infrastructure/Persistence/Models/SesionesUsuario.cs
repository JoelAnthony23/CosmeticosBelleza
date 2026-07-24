using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class SesionesUsuario
{
    public int IdSesion { get; set; }

    public int? IdUsuario { get; set; }

    public string? Token { get; set; }

    public string? Ip { get; set; }

    public string? Navegador { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public bool? Estado { get; set; }
}
