using Logger;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<ICustomLogger, CustomLogger>();
builder.Services.AddHostedService<WorkerService>();

var host = builder.Build();
host.Run();
