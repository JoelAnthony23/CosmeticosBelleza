using Application.DTOs.Marca.Request;
using Application.DTOs.Marca.Response;
using Application.DTOs.Usuarios.Response;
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
    public class MarcaService : IMarcaService
    {
        private readonly AppDbContext _context;
        public MarcaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task ActualizarMarcaAsync(int id, MarcaRequest request)
        {
            var marca = await _context.Marcas
               .FirstOrDefaultAsync(x => x.IdMarca == id);

            if (marca == null)
                throw new Exception("La marca no existe");

            marca.Nombre = request.Nombre;
            marca.Estado = request.Estado;
         

            await _context.SaveChangesAsync();
        }

        public async Task<int> CrearMarcaAsync(MarcaRequest request)
        {
            var existeNombre = await _context.Marcas
                 .AnyAsync(x => x.Nombre == request.Nombre);

            if (existeNombre)
                throw new Exception("El email ya está registrado");
        

            var marca = new Marca
            {
                Nombre = request.Nombre,
                Estado = request.Estado
            };

            _context.Marcas.Add(marca);
            await _context.SaveChangesAsync();

            return marca.IdMarca;
        }

        public async Task<List<MarcaResponse>> ListaMarcaAsync()
        {
            return await _context.Marcas
               // .Where(x => x.Estado == true)
                .Select(x => new MarcaResponse
                {
                    IdMarca = x.IdMarca,
                    Nombre = x.Nombre,                  
                    Estado = x.Estado
                }).ToListAsync();
        }

        public async Task<MarcaResponse?> ObtenerMarcaPorIdAsync(int id)
        {
            return await _context.Marcas              
               .Where(x => x.IdMarca == id)
               .Select(x => new MarcaResponse
               {
                  IdMarca = x.IdMarca,
                   Nombre = x.Nombre,                   
                   Estado = x.Estado
               })
               .FirstOrDefaultAsync();
        }
    }
}
