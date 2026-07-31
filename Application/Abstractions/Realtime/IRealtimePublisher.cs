using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.Realtime
{
    public interface IRealtimePublisher
    {
        Task PublishToAllAsync<T>(
            string eventName,
            T data,
            CancellationToken cancellationToken = default);

        Task PublishToGroupAsync<T>(
            string groupName,
            string eventName,
            T data,
            CancellationToken cancellationToken = default);

        Task PublishToUserAsync<T>(
            string userId,
            string eventName,
            T data,
            CancellationToken cancellationToken = default);
    }
}
