using Application.DTOs.Almacen.Request;
using Application.DTOs.Almacen.Response;
using Application.Interfaces;
using Domain.Entities;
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
    public class AlmacenService : IAlmacenService
    {
        private readonly AppDbContext _context;


        public AlmacenService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<AlmacenResponse> CrearAsync(CrearAlmacenRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Nombre))
            {
                throw new ArgumentException("El nombre del almacén es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(request.Abreviatura))
            {
                throw new ArgumentException("La abreviatura es obligatoria.");
            }

            request.Abreviatura = request.Abreviatura
                .Trim()
                .ToUpperInvariant();

            var existeAbreviatura = await ExisteAbreviaturaAsync(request.Abreviatura, cancellationToken);

            if (existeAbreviatura)
            {
                throw new InvalidOperationException("Ya existe un almacén con esa abreviatura.");
            }

            if (request.EsPrincipal)
            {
                var existePrincipal =
                    await ExisteAlmacenPrincipalAsync(request.IdTienda, cancellationToken: cancellationToken);

                if (existePrincipal)
                {
                    throw new InvalidOperationException("La tienda ya tiene un almacén principal.");
                }
            }

            return await CrearAsync(request, cancellationToken);
        }
        public async Task<bool> ActualizarAsync(int idAlmacen, ActualizarAlmacenRequest request, CancellationToken cancellationToken = default
       )
        {
            if (idAlmacen <= 0)
            {
                throw new ArgumentException("El identificador del almacén no es válido.");
            }

            if (string.IsNullOrWhiteSpace(request.Nombre))
            {
                throw new ArgumentException("El nombre del almacén es obligatorio.");
            }

            if (request.EsPrincipal)
            {
                var existePrincipal = await ExisteAlmacenPrincipalAsync(request.IdTienda, idAlmacen, cancellationToken);

                if (existePrincipal)
                {
                    throw new InvalidOperationException("La tienda ya tiene otro almacén principal.");
                }
            }

            return await ActualizarAsync(idAlmacen, request, cancellationToken);
        }

        public async Task<bool> CambiarEstadoAsync(int idAlmacen, bool estado, CancellationToken cancellationToken = default)
        {
            var almacen = await _context.Almacenes
                .FirstOrDefaultAsync(
                    x => x.IdAlmacen == idAlmacen,
                    cancellationToken
                );

            if (almacen is null)
            {
                return false;
            }

            almacen.Estado = estado;
            almacen.FechaActualizacion = DateTime.Now;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> ExisteAbreviaturaAsync(string abreviatura, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(abreviatura))
            {
                return false;
            }

            var valorNormalizado = abreviatura
                .Trim()
                .ToUpperInvariant();

            return await _context.Almacenes
                .AsNoTracking()
                .AnyAsync(
                    x =>
                        x.Abreviatura != null &&
                        x.Abreviatura.ToUpper() == valorNormalizado,
                    cancellationToken
                );
        }

        public async Task<bool> ExisteAlmacenPrincipalAsync(int idTienda, int? idAlmacenExcluir = null, CancellationToken cancellationToken = default)
        {
            var consulta = _context.Almacenes
                .AsNoTracking()
                .Where(x =>
                    x.IdTienda == idTienda &&
                    x.EsPrincipal == true &&
                    x.Estado == true
                );

            if (idAlmacenExcluir.HasValue)
            {
                consulta = consulta.Where(
                    x => x.IdAlmacen != idAlmacenExcluir.Value
                );
            }

            return await consulta.AnyAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<AlmacenResponse>> ListarAsync(CancellationToken cancellationToken = default)
        {
            var almacenes =
                await _context.Almacenes.AsNoTracking().Include(x => x.IdTiendaNavigation).OrderBy(x => x.Nombre).ToListAsync(cancellationToken);

            return almacenes
                .Select(x => new AlmacenResponse
                {
                    IdAlmacen = x.IdAlmacen,
                    IdTienda = x.IdTienda,
                    Codigo = x.Codigo ?? string.Empty,
                    Abreviatura = x.Abreviatura ?? string.Empty,
                    Nombre = x.Nombre,
                    Tipo = x.Tipo ?? string.Empty,
                    Descripcion = x.Descripcion,
                    Direccion = x.Direccion,
                    EsPrincipal = x.EsPrincipal ?? false,
                    PermiteVenta = x.PermiteVenta ?? false,
                    Estado = x.Estado ?? false,
                    FechaCreacion = x.FechaCreacion,
                    Tienda = x.IdTiendaNavigation?.Nombre ?? string.Empty
                })
                .ToList();
        }

        public async Task<AlmacenResponse?> ObtenerDetallePorIdAsync(int idAlmacen, CancellationToken cancellationToken = default)
        {
            return await _context.Almacenes
                .AsNoTracking()
                .Where(x => x.IdAlmacen == idAlmacen)
                .Select(x => new AlmacenResponse
                {
                    IdAlmacen = x.IdAlmacen,
                    IdTienda = x.IdTienda,
                    Codigo = x.Codigo ?? string.Empty,
                    Abreviatura = x.Abreviatura ?? string.Empty,
                    Nombre = x.Nombre,
                    Tipo = x.Tipo ?? string.Empty,
                    Descripcion = x.Descripcion,
                    Direccion = x.Direccion,
                    EsPrincipal = x.EsPrincipal ?? false,
                    PermiteVenta = x.PermiteVenta ?? false,
                    Estado = x.Estado ?? false,
                    FechaCreacion = x.FechaCreacion,
                    Tienda = x.IdTiendaNavigation != null
                        ? x.IdTiendaNavigation.Nombre
                        : string.Empty
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Almacen?> ObtenerEntidadPorIdAsync(int idAlmacen, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Almacenes
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.IdAlmacen == idAlmacen,
                    cancellationToken
                );

            if (entity is null)
                return null;

            return new Almacen
            {
                IdAlmacen = entity.IdAlmacen,
                IdTienda = entity.IdTienda,
                Codigo = entity.Codigo ?? string.Empty,
                Abreviatura = entity.Abreviatura ?? string.Empty,
                Nombre = entity.Nombre,
                Tipo = entity.Tipo ?? string.Empty,
                Descripcion = entity.Descripcion,
                Direccion = entity.Direccion,
                EsPrincipal = entity.EsPrincipal ?? false,
                PermiteVenta = entity.PermiteVenta ?? false,
                Estado = entity.Estado ?? false,
                IdUsuarioCreacion = entity.IdUsuarioCreacion,
                FechaCreacion = entity.FechaCreacion,
                FechaActualizacion = entity.FechaActualizacion
            };
        }
    }
}
