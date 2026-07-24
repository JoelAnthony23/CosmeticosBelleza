using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.Models;

public partial class Permiso
{
    public int IdPermiso { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public string? Codigo { get; set; }

    public virtual ICollection<Role> IdRols { get; set; } = new List<Role>();
}
