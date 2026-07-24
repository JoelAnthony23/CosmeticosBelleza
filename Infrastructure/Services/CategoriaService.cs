using Application.DTOs.Categoria.Request;
using Application.DTOs.Categoria.Response;
using Application.DTOs.Marca.Response;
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
    public class CategoriaService : ICategoriaService
    {
        private readonly AppDbContext _context;
        public CategoriaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task ActualizarCategoriaAsync(int id, CategoriaRequest request)
        {
            var categoria = await _context.Categorias
              .FirstOrDefaultAsync(x => x.IdCategoria == id);

            if (categoria == null)
                throw new Exception("La categoria no existe");

            categoria.Nombre = request.Nombre;
            categoria.Descripcion = request.Descripcion;
            categoria.Estado = request.Estado;


            await _context.SaveChangesAsync();
        }

        public async Task<int> CrearCategoriaAsync(CategoriaRequest request)
        {
            var existeNombre = await _context.Categorias
                .AnyAsync(x => x.Nombre == request.Nombre);

            if (existeNombre)
                throw new Exception("El nombre ya está registrado");


            var categoria = new Categoria
            {
                Nombre = request.Nombre,
                Descripcion = request.Descripcion,
                Estado = request.Estado
            };

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            return categoria.IdCategoria;
        }

        public async Task<List<CategoriaResponse>> ListaCategoriaAsync()
        {
            return await _context.Categorias
          // .Where(x => x.Estado == true)
          .Select(x => new CategoriaResponse
          {
              IdCategoria = x.IdCategoria,
              Nombre = x.Nombre,
              Descripcion = x.Descripcion,
              Estado = x.Estado
          }).ToListAsync();
        }

        public async Task<CategoriaResponse?> ObtenerCategoriaPorIdAsync(int id)
        {
            return await _context.Categorias
              .Where(x => x.IdCategoria == id)
              .Select(x => new CategoriaResponse
              {
                  IdCategoria = x.IdCategoria,
                  Nombre = x.Nombre,
                  Descripcion = x.Descripcion,
                  Estado = x.Estado
              })
              .FirstOrDefaultAsync();
        }
    }
}
