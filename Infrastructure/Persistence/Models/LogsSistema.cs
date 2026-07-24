using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class LogsSistema
{
    public int IdLog { get; set; }

    public int? IdUsuario { get; set; }

    public string? Modulo { get; set; }

    public string? Accion { get; set; }

    public string? Descripcion { get; set; }

    public DateTime? FechaLog { get; set; }
}
