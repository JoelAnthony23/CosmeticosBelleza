using Application.DTOs.Almacen.Request;
using Application.DTOs.Almacen.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using Domain.Entities;


namespace Application.Interfaces
{
    public interface IAlmacenService
    {
        Task<IReadOnlyCollection<AlmacenResponse>> ListarAsync(CancellationToken cancellationToken = default);

        Task<AlmacenResponse?> ObtenerDetallePorIdAsync(int idAlmacen, CancellationToken cancellationToken = default);

        Task<Almacen?> ObtenerEntidadPorIdAsync(int idAlmacen, CancellationToken cancellationToken = default);

        Task<bool> ExisteAbreviaturaAsync(string abreviatura, CancellationToken cancellationToken = default);

        Task<bool> ExisteAlmacenPrincipalAsync(int idTienda, int? idAlmacenExcluir = null, CancellationToken cancellationToken = default);

        Task<AlmacenResponse> CrearAsync(CrearAlmacenRequest request, CancellationToken cancellationToken = default);

        Task<bool> ActualizarAsync(int idAlmacen, ActualizarAlmacenRequest request, CancellationToken cancellationToken = default);
        Task<bool> CambiarEstadoAsync(    int idAlmacen,    bool estado,    CancellationToken cancellationToken = default);


    }
}
