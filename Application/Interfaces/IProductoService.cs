using Application.DTOs.Categoria.Request;
using Application.DTOs.Categoria.Response;
using Application.DTOs.Producto.ProductoRequest;
using Application.DTOs.Producto.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IProductoService
    {
        Task<int> CrearProductoAsync(ProductoRequest request);
        Task ActualizarProductoAsync(int id, ProductoRequest request);
        Task<ProductoResponse?> ObtenerProductoPorIdAsync(int id);
        Task<List<ProductoResponse>> ListaProductoAsync();
    }
}
