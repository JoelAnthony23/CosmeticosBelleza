using Application.DTOs.Inventario.Request;
using Application.DTOs.Inventario.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IInventarioService
    {
        Task<decimal> ObtenerStockAsync(int idAlmacen, long idProducto, CancellationToken cancellationToken = default);

        Task<MovimientoInventarioResponse> RegistrarMovimientoAsync(RegistrarMovimientoRequest request, CancellationToken cancellationToken = default);
    }
}
