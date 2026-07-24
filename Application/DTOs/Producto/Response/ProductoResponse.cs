using Application.DTOs.Categoria.Response;
using Application.DTOs.Marca.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Producto.Response
{
    public class ProductoResponse
    {
        public int IdProducto { get; set; }
        public string CodigoBarra { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public CategoriaResponse? OCategoria { get; set; }
        public MarcaResponse? OMarca { get; set; }
        //public int? IdCategoria { get; set; }
        //public string? NombreCategoria { get; set; } = string.Empty;
        //public string? DescripcionCategoria { get; set; } = string.Empty;
        //public int? IdMarca { get; set; }
        //public string? DescripcionMarca { get; set; } = string.Empty;
        public decimal? PrecioCompra { get; set; }
        public decimal? PrecioVenta { get; set; }
        public int? StockMinimo { get; set; }
        public bool? Estado { get; set; }
    }
}
