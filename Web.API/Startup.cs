using Application.Abstractions.Realtime;
using Application.Interfaces;
using Application.Inventario.Commands.RegistrarMovimiento;
using Infrastructure.Persistence;
using Infrastructure.RealTime.Services;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Infrastructure.RealTime.Hubs;
using MediatR;
namespace web.API
{
    public class Startup
    {
        public IConfiguration Configuration { get; }
        private readonly IWebHostEnvironment _environment;
        private readonly string _MyCors = "MyCors";
        public Startup(IConfiguration configuration, IWebHostEnvironment environment)
        {
            Configuration = configuration;
            _environment = environment;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            var connectionString =
                   Configuration.GetConnectionString("DefaultConnection")
                   ?? throw new InvalidOperationException(
                       "No se encontró ConnectionStrings:DefaultConnection.");

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddControllers();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUsuariosService, UsuariosService>();
            services.AddScoped<IRolService, RolService>();
            services.AddScoped<IMarcaService, MarcaService>();
            services.AddScoped<ICategoriaService, CategoriaService>();
            services.AddScoped<IProductoService, ProductoService>();
            services.AddScoped<IAlmacenService, AlmacenService>();
            services.AddScoped<IInventarioService, InventarioService>();
            services.AddScoped<IRealtimePublisher, SignalRRealtimePublisher>();
            services.AddMediatR(configuration =>
            {
                configuration.RegisterServicesFromAssembly(
                    typeof(RegistrarMovimientoCommand).Assembly);
            });

            services.AddSignalR();
            services.AddAuthentication();
            services.AddAuthorization();
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = Configuration["Jwt:Issuer"],
                        ValidAudience = Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(
                                Configuration["Jwt:Key"]
                                ?? throw new InvalidOperationException(
                                    "No se encontró Jwt:Key."))
                        )
                    };
                });

          //  services.AddAuthorization();
    
            services.AddCors(options =>
            {
                options.AddPolicy(name: _MyCors, builder =>
                {
                    builder
                        .WithOrigins(
                            "http://localhost:7000",
                            "https://proyect-app.runasp.net",
                            "http://127.0.0.1:5500",
                            "http://localhost:5500",
                            "http://127.0.0.1:5501",
                            "http://localhost:5501"
                          
                        )
                        //.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod().AllowCredentials();
                });

            });
        }

        public void Configure(WebApplication app, IWebHostEnvironment env)
        {
            app.UseSwagger();

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint(
                    "/swagger/v1/swagger.json",
                    "web.API v1"
                );
            });
            app.UseCors(_MyCors);
            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.MapHub<RealtimeHub>("/hubs/realtime");

        }
    }
}
