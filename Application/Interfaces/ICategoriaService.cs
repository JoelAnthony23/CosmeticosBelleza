using Application.DTOs.Categoria.Request;
using Application.DTOs.Categoria.Response;
using Application.DTOs.Marca.Request;
using Application.DTOs.Marca.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ICategoriaService
    {
        Task<int> CrearCategoriaAsync(CategoriaRequest request);
        Task ActualizarCategoriaAsync(int id, CategoriaRequest request);
        Task<CategoriaResponse?> ObtenerCategoriaPorIdAsync(int id);
        Task<List<CategoriaResponse>> ListaCategoriaAsync();
    }
}
