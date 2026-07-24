using Application.DTOs.Login.Request;
using Application.DTOs.Login.Response;
using Application.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

//using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Services
{
    public class AuthService(AppDbContext context, IConfiguration configuration) : IAuthService
    {
        private readonly AppDbContext _context = context;
        private readonly IConfiguration _configuration = configuration;

        //public Task<LoginResponse?> LoginAsync(LoginRequest request)
        //{
        //    throw new NotImplementedException();
        //}

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            var usuario = await _context.Usuarios.Include(u => u.IdRolNavigation)
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.Estado == true);
            if (usuario == null)
                return null;
           // var passwordHash = BCrypt.Net.BCrypt.HashPassword("123456");
            bool passwordValido = BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash);

            if (!passwordValido)
                return null;

            var permisos = await _context.Roles
                .Where(r => r.IdRol == usuario.IdRol)
                .SelectMany(r => r.IdPermisos)
                .Select(p => p.Codigo)
                .ToListAsync();
            var token = GenerarToken(
                usuario.IdUsuario,
                usuario.Email,
                usuario.IdRolNavigation.Nombre,
                permisos
            );

            return new LoginResponse
            {
                Token = token,
               
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Rol = usuario.IdRolNavigation.Nombre,
                Permisos = permisos
            };

        }
        private string GenerarToken(int idUsuario, string email, string rol, List<string> permisos) {
            var claims = new List<Claim> {
                new(ClaimTypes.NameIdentifier, idUsuario.ToString()), 
                new(ClaimTypes.Email, email),
                new(ClaimTypes.Role, rol) };
            foreach (var permiso in permisos) { 
                claims.Add(new Claim("permiso", permiso));
            } 
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                        issuer: _configuration["Jwt:Issuer"],
                        audience: _configuration["Jwt:Audience"],
                        claims: claims, expires: DateTime.UtcNow.AddHours(8), 
                        signingCredentials: credentials); 
            return new JwtSecurityTokenHandler().WriteToken(token); 
        }
    }
}
