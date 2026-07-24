using Application.DTOs.Roles.Request;
using Application.DTOs.Roles.Response;
using Application.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class RolService : IRolService
    {
        private readonly AppDbContext _context;

        public RolService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RolResponse>> ListarRolesAsync()
        {
            return await _context.Roles
                .Select(r => new RolResponse
                {
                    IdRol = r.IdRol,
                    Nombre = r.Nombre
                })
                .ToListAsync();
        }

        public async Task<int> CrearRolAsync(CrearRolRequest request)
        {
            var existe = await _context.Roles
                .AnyAsync(r => r.Nombre == request.Nombre);

            if (existe)
                throw new Exception("El rol ya existe");

            var rol = new Role
            {
                Nombre = request.Nombre
            };

            _context.Roles.Add(rol);
            await _context.SaveChangesAsync();

            return rol.IdRol;
        }

        public async Task<List<PermisoResponse>> ListarPermisosAsync()
        {
            return await _context.Permisos
                .Select(r => new PermisoResponse
                {
                    IdPermiso = r.IdPermiso,
                    Nombre = r.Nombre,
                    Descripcion = r.Descripcion,
                    Codigo  = r.Codigo
                })
                .ToListAsync();
        }
        public async Task<List<PermisoResponse>> ListarPermisosPorRolAsync(int idRol)
        {
            return await _context.Roles
                .Where(r => r.IdRol == idRol)
                .SelectMany(r => r.IdPermisos)
                .Select(p => new PermisoResponse
                {
                    IdPermiso = p.IdPermiso,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Codigo = p.Codigo
                })
                .ToListAsync();
        }

        public async Task AsignarPermisosAsync(int idRol, AsignarPermisosRolRequest request)
        {
            var rol = await _context.Roles
        .Include(r => r.IdPermisos)
        .FirstOrDefaultAsync(r => r.IdRol == idRol);

            if (rol == null)
                throw new Exception("El rol no existe");

            var permisosNuevos = await _context.Permisos
                .Where(p => request.IdPermisos.Contains(p.IdPermiso))
                .ToListAsync();

            if (permisosNuevos.Count != request.IdPermisos.Distinct().Count())
                throw new Exception("Uno o más permisos no existen");

            foreach (var permiso in permisosNuevos)
            {
                bool yaAsignado = rol.IdPermisos
                    .Any(p => p.IdPermiso == permiso.IdPermiso);

                if (!yaAsignado)
                {
                    rol.IdPermisos.Add(permiso);
                }
            }

            await _context.SaveChangesAsync();
        }
        public async Task QuitarPermisoAsync(int idRol, AsignarPermisosRolRequest request)
        {
            var rol = await _context.Roles
                .Include(r => r.IdPermisos)
                .FirstOrDefaultAsync(r => r.IdRol == idRol);

            if (rol == null)
                throw new Exception("El rol no existe");

            var idsPermisos = request.IdPermisos.Distinct().ToList();

            var permisosAQuitar = rol.IdPermisos
            .Where(p => idsPermisos.Contains(p.IdPermiso))
            .ToList();

            if (!permisosAQuitar.Any())
                throw new Exception("Ninguno de los permisos enviados está asignado a este rol");

            foreach (var permiso in permisosAQuitar)
            {
                rol.IdPermisos.Remove(permiso);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<int> CrearPermisoAsync(CrearPermisoRequest request)
        {
            var existe = await _context.Permisos
                .AnyAsync(r => r.Nombre == request.Nombre);

            if (existe)
                throw new Exception("El permiso ya existe");

            var permiso = new Permiso
            {
                Nombre = request.Nombre,
                Descripcion = request.Descripcion,
                Codigo = request.Codigo
            };

            _context.Permisos.Add(permiso);
            await _context.SaveChangesAsync();

            return permiso.IdPermiso;
        }
    }

}
