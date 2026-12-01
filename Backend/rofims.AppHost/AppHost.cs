var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("myredis");

builder.AddProject<Projects.rab_Api>("rab-api")
    .WithReference(redis);



builder.Build().Run();
