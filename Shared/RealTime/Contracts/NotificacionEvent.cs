using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.RealTime.Contracts
{
    public class NotificacionEvent
    {
        public string Titulo { get; init; } = string.Empty;

        public string Mensaje { get; init; } = string.Empty;

        public string Tipo { get; init; } = "INFO";

        public string? Url { get; init; }
    }
}
