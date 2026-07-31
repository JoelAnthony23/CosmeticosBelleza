using Application.DTOs.Inventario.Request;
using Application.DTOs.Inventario.Response;
using Application.Interfaces;
using Infrastructure.Persistence; // Add this using if ApplicationDbContext is in this namespace
using Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class InventarioService : IInventarioService
    {
        private readonly AppDbContext _context;

        public InventarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> ObtenerStockAsync(
            int idAlmacen,
            long idProducto,
            CancellationToken cancellationToken = default)
        {
            var stock = await _context.StockAlmacens
                .Where(x =>
                    x.IdAlmacen == idAlmacen &&
                    x.IdProducto == idProducto)
                .Select(x => (decimal?)x.Cantidad)
                .FirstOrDefaultAsync(cancellationToken);

            if (stock is null)
                throw new Exception(
                    "No existe stock para el producto y almacén seleccionados.");

            return stock.Value;
        }
        public async Task<MovimientoInventarioResponse> RegistrarMovimientoAsync(
     RegistrarMovimientoRequest request,
     CancellationToken cancellationToken = default)
        {
            var stock = await _context.StockAlmacens
                .FirstOrDefaultAsync(
                    x => x.IdAlmacen == request.IdAlmacen &&
                         x.IdProducto == request.IdProducto,
                    cancellationToken);

            if (stock == null)
                throw new Exception(
                    "No existe stock para este producto y almacén.");

            if (request.Cantidad <= 0)
                throw new Exception(
                    "La cantidad debe ser mayor que cero.");

            var tipoMovimiento = request.TipoMovimiento
                .Trim()
                .ToUpperInvariant();

            var stockAnterior = stock.Cantidad.GetValueOrDefault();

            var stockActual = tipoMovimiento switch
            {
                "ENTRADA" => stockAnterior + request.Cantidad,
                "SALIDA" => stockAnterior - request.Cantidad,
                _ => throw new Exception(
                    "El tipo de movimiento debe ser ENTRADA o SALIDA.")
            };

            if (stockActual < 0)
                throw new Exception("Stock insuficiente.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    cancellationToken);

            try
            {
                // Para columnas PostgreSQL timestamp without time zone
                var fechaActual = DateTime.SpecifyKind(
                    DateTime.Now,
                    DateTimeKind.Unspecified);

                stock.Cantidad = stockActual;
                stock.FechaActualizacion = fechaActual;

                var movimiento = new MovimientosInventario
                {
                    IdAlmacen = request.IdAlmacen,
                    IdProducto = request.IdProducto,
                    Cantidad = request.Cantidad,
                    TipoMovimiento = tipoMovimiento,
                    Motivo = request.DocumentoReferencia,
                    IdUsuario = request.IdUsuario,
                    FechaMovimiento = fechaActual
                };

                _context.MovimientosInventarios.Add(movimiento);

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new MovimientoInventarioResponse
                {
                    IdAlmacen = request.IdAlmacen,
                    IdProducto = request.IdProducto,
                    Cantidad = request.Cantidad,
                    StockAnterior = stockAnterior,
                    StockActual = stockActual,
                    Diferencia = stockActual - stockAnterior,
                    TipoMovimiento = tipoMovimiento,
                    DocumentoReferencia = request.DocumentoReferencia
                };
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
