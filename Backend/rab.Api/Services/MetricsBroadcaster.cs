using Microsoft.AspNetCore.SignalR;
using rab.Api.Hubs;

namespace rab.Api.Services
{
    public class MetricsBroadcaster : BackgroundService
    {
        private readonly SystemMetricsService _metricsService;
        private readonly IHubContext<MetricsHub> _hubContext;
        private readonly int _intervalMs;

        public MetricsBroadcaster(
            SystemMetricsService metricsService,
            IHubContext<MetricsHub> hubContext,
            IConfiguration configuration)
        {
            _metricsService = metricsService;
            _hubContext = hubContext;
            _intervalMs = configuration.GetValue("Monitoring:BroadcastIntervalMs", 2000);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Skip the metrics sample + broadcast entirely when no client is
                    // connected to the metrics hub. The sample is cheap now, but there
                    // is no reason to run it 24/7 against an empty audience.
                    if (MetricsHub.HasSubscribers)
                    {
                        var metrics = _metricsService.GetMetrics();
                        await _hubContext.Clients.All.SendAsync("ReceiveMetrics", metrics, stoppingToken);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[MetricsBroadcaster] Error: {ex.Message}");
                }

                try
                {
                    await Task.Delay(_intervalMs, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}
