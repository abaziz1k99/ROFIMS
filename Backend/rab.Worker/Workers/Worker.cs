
using Logger;
using Microsoft.Extensions.DependencyInjection;

namespace Worker
{
    public class WorkerService : BackgroundService
    {
        private readonly ICustomLogger log;
        private readonly IServiceProvider provider;

        public WorkerService(ICustomLogger _log, IServiceProvider _provider)
        {
            log= _log;
            provider= _provider;
            var scope=provider.CreateScope();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var Status = "";
                try
                {
                
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
                await Task.Delay(100, stoppingToken);
            }
        }
    }
}