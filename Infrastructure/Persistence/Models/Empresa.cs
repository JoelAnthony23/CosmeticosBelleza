using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class Empresa
{
    public int IdEmpresa { get; set; }

    public string RazonSocial { get; set; } = null!;

    public string? NombreComercial { get; set; }

    public string Ruc { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public bool? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual ICollection<Tienda> Tienda { get; set; } = new List<Tienda>();
}
