using Application.Abstractions.Realtime;
using Application.DTOs.Inventario.Request;
using Application.Interfaces;
using MediatR;
using Shared.RealTime;
using Shared.RealTime.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventario.Commands.RegistrarMovimiento
{
    public sealed class RegistrarMovimientoHandler : IRequestHandler<RegistrarMovimientoCommand>
    {
        private readonly IInventarioService _repository;
        private readonly IRealtimePublisher _realtimePublisher;

        public RegistrarMovimientoHandler(IInventarioService repository, IRealtimePublisher realtimePublisher)
        {
            _repository = repository;
            _realtimePublisher = realtimePublisher;
        }

        public async Task Handle(RegistrarMovimientoCommand request, CancellationToken cancellationToken)
        {
            var stockAnterior =
                await _repository.ObtenerStockAsync(request.IdAlmacen, request.IdProducto, cancellationToken);
          
            var movimientoRequest = new RegistrarMovimientoRequest
            {
                IdAlmacen = request.IdAlmacen,
                IdProducto = request.IdProducto,
                Cantidad = request.Cantidad,
                TipoMovimiento = request.TipoMovimiento,
                DocumentoReferencia = request.DocumentoReferencia,
                IdUsuario = request.IdUsuario
            };


            var resultadoMovimiento =
                await _repository.RegistrarMovimientoAsync(movimientoRequest, cancellationToken);

            var evento = new StockActualizadoEvent
            {
                IdAlmacen = request.IdAlmacen,
                IdProducto = request.IdProducto,
                CantidadAnterior = stockAnterior,
                CantidadActual = resultadoMovimiento.StockActual,
                Diferencia = resultadoMovimiento.StockActual - resultadoMovimiento.StockAnterior,
                TipoMovimiento = request.TipoMovimiento,
                DocumentoReferencia = request.DocumentoReferencia
            };

            await _realtimePublisher.PublishToGroupAsync(RealtimeGroups.Almacen(request.IdAlmacen),
                RealtimeEventNames.StockActualizado, evento, cancellationToken);
        }
    }
}
