using Microsoft.AspNetCore.SignalR;

namespace rab.Api.Hubs
{
    public class MetricsHub : Hub
    {
        // Live subscriber count so the MetricsBroadcaster can skip the (expensive,
        // WMI-backed) metrics refresh + broadcast entirely when nobody is watching.
        private static int _subscriberCount;

        /// <summary>True when at least one client is connected to the metrics hub.</summary>
        public static bool HasSubscribers => Volatile.Read(ref _subscriberCount) > 0;

        public override Task OnConnectedAsync()
        {
            Interlocked.Increment(ref _subscriberCount);
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            Interlocked.Decrement(ref _subscriberCount);
            return base.OnDisconnectedAsync(exception);
        }
    }
}
