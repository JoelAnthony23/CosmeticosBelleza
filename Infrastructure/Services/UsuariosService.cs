using Application.DTOs.Usuarios.Request;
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
    public class UsuariosService : IUsuariosService
    {
        private readonly AppDbContext _context;
        public UsuariosService(AppDbContext context) {
            _context = context;
        }
        public async Task<int> CrearUsuarioAsync(CrearUsuarioRequest request)
        {
            var existeEmail = await _context.Usuarios
                .AnyAsync(x => x.Email == request.Email);

            if (existeEmail)
                throw new Exception("El email ya está registrado");

            var rolExiste = await _context.Roles
                .AnyAsync(x => x.IdRol == request.IdRol);

            if (!rolExiste)
                throw new Exception("El rol no existe");

            var usuario = new Usuario
            {
                Nombre = request.Nombre,
                Apellido = request.Apellido,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                IdRol = request.IdRol
             
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return usuario.IdUsuario;
        }
        public async Task ActualizarUsuarioAsync(int id, ActualizarUsuarioRequest request)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(x => x.IdUsuario == id);

            if (usuario == null)
                throw new Exception("El usuario no existe");

            var emailExiste = await _context.Usuarios
                .AnyAsync(x => x.Email == request.Email && x.IdUsuario != id);

            if (emailExiste)
                throw new Exception("El email ya está registrado por otro usuario");

            var rolExiste = await _context.Roles
                .AnyAsync(x => x.IdRol == request.IdRol);

            if (!rolExiste)
                throw new Exception("El rol no existe");

            usuario.Nombre = request.Nombre;
            usuario.Apellido = request.Apellido;
            usuario.Email = request.Email;
            usuario.IdRol = request.IdRol;
            usuario.Estado = request.Estado;

            await _context.SaveChangesAsync();
        }
        public async Task<UsuarioResponse?> ObtenerUsuarioPorIdAsync(int id)
        {
            return await _context.Usuarios
                .Include(x => x.IdRolNavigation)
                .Where(x => x.IdUsuario == id)
                .Select(x => new UsuarioResponse
                {
                    IdUsuario = x.IdUsuario,
                    Nombre = x.Nombre,
                    Apellido = x.Apellido,
                    Email = x.Email,
                    IdRol = x.IdRol,
                    Rol = x.IdRolNavigation.Nombre,
                    Estado = x.Estado
                })
                .FirstOrDefaultAsync();
        }
        public async Task<List<UsuarioResponse>> ListaUsuarioAsync()
        {
            return await _context.Usuarios
                .Include(x => x.IdRolNavigation)
                .Where(x => x.Estado == true)
                .Select(x => new UsuarioResponse
                {
                    IdUsuario = x.IdUsuario,
                    Nombre = x.Nombre,
                    Apellido = x.Apellido,
                    Email = x.Email,
                    IdRol = x.IdRol,
                    Rol = x.IdRolNavigation.Nombre,
                    Estado = x.Estado
                }).ToListAsync();
        }
    }
}
