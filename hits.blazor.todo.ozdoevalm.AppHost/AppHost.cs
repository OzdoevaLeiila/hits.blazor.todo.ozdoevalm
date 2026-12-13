var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.hits_blazor_todo_ozdoevalm_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.hits_blazor_todo_ozdoevalm_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
