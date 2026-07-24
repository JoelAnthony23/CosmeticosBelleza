using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Marca.Request
{
    public class MarcaRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public bool Estado { get; set; } = false;
    }
}
