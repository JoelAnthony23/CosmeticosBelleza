using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.RealTime.Contracts
{
    public sealed class RealtimeEvent<T>
    {
        public string EventName { get; init; } = string.Empty;

        public string Module { get; init; } = string.Empty;

        public string? EntityId { get; init; }

        public DateTimeOffset Timestamp { get; init; }
            = DateTimeOffset.UtcNow;

        public T? Data { get; init; }
    }
}
