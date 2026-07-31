using Application.Abstractions.Realtime;
using Infrastructure.RealTime.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
namespace Infrastructure.RealTime
{
    public static class RealtimeDependencyInjection
    {
        public static IServiceCollection AddRealtimeInfrastructure(
            this IServiceCollection services)
        {
            services.AddSignalR(options =>
            {
                options.EnableDetailedErrors = false;
            });

            services.AddScoped<
                IRealtimePublisher,
                SignalRRealtimePublisher>();

            return services;
        }
    }
}
