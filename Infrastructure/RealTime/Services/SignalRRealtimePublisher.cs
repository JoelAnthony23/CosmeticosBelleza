using Application.Abstractions.Realtime;
using Infrastructure.RealTime.Hubs;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.RealTime.Services
{
    public sealed class SignalRRealtimePublisher
        : IRealtimePublisher
    {
        private readonly IHubContext<RealtimeHub> _hubContext;

        public SignalRRealtimePublisher(
            IHubContext<RealtimeHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task PublishToAllAsync<T>(
            string eventName,
            T data,
            CancellationToken cancellationToken = default)
        {
            return _hubContext.Clients.All.SendAsync(
                eventName,
                data,
                cancellationToken);
        }

        public Task PublishToGroupAsync<T>(
            string groupName,
            string eventName,
            T data,
            CancellationToken cancellationToken = default)
        {
            return _hubContext.Clients
                .Group(groupName)
                .SendAsync(
                    eventName,
                    data,
                    cancellationToken);
        }

        public Task PublishToUserAsync<T>(
            string userId,
            string eventName,
            T data,
            CancellationToken cancellationToken = default)
        {
            return _hubContext.Clients
                .User(userId)
                .SendAsync(
                    eventName,
                    data,
                    cancellationToken);
        }
    }
}
