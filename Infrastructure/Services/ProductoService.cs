using Application.DTOs.Categoria.Response;
using Application.DTOs.Marca.Response;
using Application.DTOs.Producto.ProductoRequest;
using Application.DTOs.Producto.Response;
using Application.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class ProductoService : IProductoService
    {
        private readonly AppDbContext _context;
        public ProductoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task ActualizarProductoAsync(int id, ProductoRequest request)
        {
            var producto = await _context.Productos
            .FirstOrDefaultAsync(x => x.IdProducto == id);

            if (producto == null)
                throw new Exception("Producto no encontrado");

            producto.CodigoBarra = request.CodigoBarra;
            producto.Sku = request.Sku;
            producto.Nombre = request.Nombre;
            producto.Descripcion = request.Descripcion;
            producto.IdCategoria = request.IdCategoria;
            producto.IdMarca = request.IdMarca;
            producto.PrecioCompra = request.PrecioCompra;
            producto.PrecioVenta = request.PrecioVenta;
            producto.StockMinimo = request.StockMinimo;
            producto.Estado = request.Estado;

            await _context.SaveChangesAsync();
        }

        public async Task<int> CrearProductoAsync(ProductoRequest request)
        {
            var existeProducto = await _context.Productos
                .AnyAsync(x => x.Nombre == request.Nombre);

            if (existeProducto)
                throw new Exception("El producto ya está registrado");

            var producto = new Producto
            {
                CodigoBarra = request.CodigoBarra,
                Sku = request.Sku,
                Nombre = request.Nombre,
                Descripcion = request.Descripcion,
                IdCategoria = request.IdCategoria,
                IdMarca = request.IdMarca,
                PrecioCompra = request.PrecioCompra,
                PrecioVenta = request.PrecioVenta,
                StockMinimo = request.StockMinimo,
                Estado = request.Estado,
                FechaCreacion = DateTime.Now
            };

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return producto.IdProducto;
        }

        public async Task<List<ProductoResponse>> ListaProductoAsync()
        {
            return await _context.Productos
                .Include(x => x.IdCategoriaNavigation)
                .Include(x => x.IdMarcaNavigation)

            .Select(x => new ProductoResponse
            {
                IdProducto = x.IdProducto,
                CodigoBarra = x.CodigoBarra,
                Sku = x.Sku,
                Nombre = x.Nombre,
                Descripcion = x.Descripcion,
                OCategoria = new CategoriaResponse
                {
                    IdCategoria = x.IdCategoria,
                    Nombre = x.IdCategoriaNavigation.Nombre,
                    Descripcion = x.IdCategoriaNavigation.Descripcion,
                },
                OMarca = new MarcaResponse
                {
                    IdMarca = x.IdMarca,
                    Nombre = x.IdMarcaNavigation.Nombre,
                },


                PrecioCompra = x.PrecioCompra,
                PrecioVenta = x.PrecioVenta,
                StockMinimo = x.StockMinimo,
                Estado = x.Estado

            }).ToListAsync();
        }

        public async Task<ProductoResponse?> ObtenerProductoPorIdAsync(int id)
        {
            return await _context.Productos
            .Where(x => x.IdProducto == id)
            .Select(x => new ProductoResponse
            {
                IdProducto = x.IdProducto,
                CodigoBarra = x.CodigoBarra,
                Sku = x.Sku,
                Nombre = x.Nombre,
                Descripcion = x.Descripcion,
                OCategoria = new CategoriaResponse
                {
                    IdCategoria = x.IdCategoria,
                 
                },
                OMarca = new MarcaResponse
                {
                    IdMarca = x.IdMarca,
               
                },
                PrecioCompra = x.PrecioCompra,
                PrecioVenta = x.PrecioVenta,
                StockMinimo = x.StockMinimo,
                Estado = x.Estado                
            })
            .FirstOrDefaultAsync();
        }
    }
}
