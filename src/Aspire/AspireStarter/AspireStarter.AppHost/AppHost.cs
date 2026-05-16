var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder
    .AddPostgres("postgres")
    .WithDataVolume() 
    .WithLifetime(ContainerLifetime.Persistent);

var catalogDb = postgres.AddDatabase("catalogdb");
var identityDb = postgres.AddDatabase("identitydb");
var inventoryDb = postgres.AddDatabase("inventorydb");

var rabbitUser = builder.AddParameter("rabbit-user", "admin");
var rabbitPassword = builder.AddParameter("rabbit-password", "admin123");
var rabbitMq = builder.AddRabbitMQ(
        "rabbitmq",
        rabbitUser,
        rabbitPassword)
    .WithManagementPlugin()
    .WithLifetime(ContainerLifetime.Persistent);

var identityService = builder.AddProject<Projects.IdentityService>("identityservice")
    .WithHttpHealthCheck("/health")
    .WithReference(identityDb)
    .WaitFor(identityDb);

var catalogService = builder.AddProject<Projects.CatalogService>("catalogservice")
    .WithHttpHealthCheck("/health")
    .WithReference(catalogDb)
    .WithReference(rabbitMq)
    .WaitFor(catalogDb)
    .WaitFor(rabbitMq);

var orderService = builder
    .AddProject<Projects.OrderService>("orderservice")
    .WithHttpHealthCheck("/health")
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq);

var inventoryService = builder
    .AddProject<Projects.InventoryService>("inventoryservice")
    .WithHttpHealthCheck("/health")
    .WithReference(inventoryDb)
    .WithReference(rabbitMq)
    .WaitFor(inventoryDb)
    .WaitFor(rabbitMq);

var mvcAPP = builder.AddProject<Projects.MVCApp>("mvcapp")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(catalogService)
    .WithReference(identityService)
    .WaitFor(catalogService)
    .WaitFor(identityService);



var apiGateway = builder
   .AddProject<Projects.ApiGateway>("apigateway")
   .WithReference(catalogService)
   .WithReference(identityService)
   .WithReference(orderService)
   .WithReference(inventoryService);




builder.Build().Run();
