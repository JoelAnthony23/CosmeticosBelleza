using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Roles.Request
{
    public class AsignarPermisosRolRequest
    {
        public List<int> IdPermisos { get; set; } = new();
    }
}
