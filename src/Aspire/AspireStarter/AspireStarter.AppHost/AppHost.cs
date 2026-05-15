var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres");
var catalogDb = postgres.AddDatabase("catalogdb");
var identityDb = postgres.AddDatabase("identitydb");

var apiService = builder.AddProject<Projects.AspireStarter_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.AspireStarter_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

var identityService = builder.AddProject<Projects.IdentityService>("identityservice")
    .WithHttpHealthCheck("/health")
    .WithReference(identityDb)
    .WaitFor(identityDb);

var catalogService = builder.AddProject<Projects.CatalogService>("catalogservice")
    .WithHttpHealthCheck("/health")
    .WithReference(catalogDb)
    .WaitFor(catalogDb);

var mvcAPP = builder.AddProject<Projects.MVCApp>("mvcapp")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(catalogService)
    .WithReference(identityService)
    .WaitFor(catalogService)
    .WaitFor(identityService);



builder.Build().Run();
