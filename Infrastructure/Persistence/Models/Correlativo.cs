using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class Correlativo
{
    public string TipoDocumento { get; set; } = null!;

    public int Anio { get; set; }

    public long UltimoNumero { get; set; }

    public DateTime FechaActualizacion { get; set; }

    public string Abreviatura { get; set; } = null!;
}
