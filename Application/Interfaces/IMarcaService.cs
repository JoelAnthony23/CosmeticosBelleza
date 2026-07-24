using Application.DTOs.Marca.Request;
using Application.DTOs.Marca.Response;
using Application.DTOs.Usuarios.Request;
using Application.DTOs.Usuarios.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IMarcaService
    {
        Task<int> CrearMarcaAsync(MarcaRequest request);
        Task ActualizarMarcaAsync(int id, MarcaRequest request);
        Task<MarcaResponse?> ObtenerMarcaPorIdAsync(int id);
        Task<List<MarcaResponse>> ListaMarcaAsync();
    }
}
