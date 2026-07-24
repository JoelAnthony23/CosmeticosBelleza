using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Producto.ProductoRequest
{
    public class ProductoRequest
    {
        public  string CodigoBarra { get; set; } = string.Empty;
        public  string Sku { get; set; } = string.Empty;
        public  string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int IdCategoria { get; set; }
        public int IdMarca { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public int StockMinimo { get; set; }
        public bool Estado { get; set; }
    }
}
