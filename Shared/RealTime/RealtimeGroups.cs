using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.RealTime
{
    public class RealtimeGroups
    {
        public static string Almacen(int idAlmacen)
        => $"almacen-{idAlmacen}";

        public static string Inventario(long idInventario)
            => $"inventario-{idInventario}";

        public static string Usuario(string usuario)
            => $"usuario-{usuario.Trim().ToLowerInvariant()}";

        public static string Modulo(string modulo)
            => $"modulo-{modulo.Trim().ToLowerInvariant()}";
    }
}
