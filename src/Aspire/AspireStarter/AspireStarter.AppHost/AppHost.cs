var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres").WithDataVolume().WithLifetime(ContainerLifetime.Persistent);
var catalogDb = postgres.AddDatabase("catalogdb");
var identityDb = postgres.AddDatabase("identitydb");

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
