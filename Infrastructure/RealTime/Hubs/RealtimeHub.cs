using Microsoft.AspNetCore.Authorization;
using Shared.RealTime;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Infrastructure.RealTime.Hubs
{
    [Authorize]
    public sealed class RealtimeHub : Hub
    {
        public Task UnirseAlmacen(int idAlmacen)
        {
            if (idAlmacen <= 0)
            {
                throw new HubException(
                    "El identificador del almacén no es válido.");
            }

            return Groups.AddToGroupAsync(
                Context.ConnectionId,
                RealtimeGroups.Almacen(idAlmacen));
        }

        public Task SalirAlmacen(int idAlmacen)
        {
            return Groups.RemoveFromGroupAsync(
                Context.ConnectionId,   
                RealtimeGroups.Almacen(idAlmacen));
        }

        public Task UnirseInventario(long idInventario)
        {
            if (idInventario <= 0)
            {
                throw new HubException(
                    "El identificador del inventario no es válido.");
            }

            return this.Groups.AddToGroupAsync(
                Context.ConnectionId,
                RealtimeGroups.Inventario(idInventario));
        }

        public Task SalirInventario(long idInventario)
        {
            return Groups.RemoveFromGroupAsync(
                Context.ConnectionId,
                RealtimeGroups.Inventario(idInventario));
        }

        public Task UnirseModulo(string modulo)
        {
            if (string.IsNullOrWhiteSpace(modulo))
            {
                throw new HubException(
                    "Debe indicar el módulo.");
            }

            return Groups.AddToGroupAsync(
                Context.ConnectionId,
                RealtimeGroups.Modulo(modulo));
        }

        public override Task OnConnectedAsync()
        {
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(
            Exception? exception)
        {
            return base.OnDisconnectedAsync(exception);
        }
    }
}
