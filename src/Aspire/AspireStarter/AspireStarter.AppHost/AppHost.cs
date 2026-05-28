var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder
    .AddPostgres("postgres")
    .WithDataVolume() 
    .WithLifetime(ContainerLifetime.Persistent);

var seq = builder.AddSeq("seq");

var catalogDb = postgres.AddDatabase("catalogdb");
var identityDb = postgres.AddDatabase("identitydb");
var inventoryDb = postgres.AddDatabase("inventorydb");
var orderDb = postgres.AddDatabase("orderdb");


var rabbitUser = builder.AddParameter("rabbit-user", "admin");
var rabbitPassword = builder.AddParameter("rabbit-password", "admin123");
var rabbitMq = builder.AddRabbitMQ(
        "rabbitmq",
        rabbitUser,
        rabbitPassword)
    .WithManagementPlugin()
    .WithLifetime(ContainerLifetime.Persistent);

var redis = builder.AddRedis("redis");

var identityService = builder.AddProject<Projects.IdentityService>("identityservice")
    .WithHttpHealthCheck("/health")
    .WithReference(identityDb)
    .WithReference(seq)
    .WaitFor(identityDb);

var catalogService = builder.AddProject<Projects.CatalogService>("catalogservice")
    .WithHttpHealthCheck("/health")
    .WithReference(catalogDb)
    .WithReference(rabbitMq)
    .WithReference(redis)
    .WithReference(seq)
    .WaitFor(catalogDb)
    .WaitFor(rabbitMq)
    .WaitFor(redis);

var inventoryService = builder
    .AddProject<Projects.InventoryService>("inventoryservice")
    .WithHttpHealthCheck("/health")
    .WithReference(inventoryDb)
    .WithReference(rabbitMq)
    .WithReference(seq)
    .WaitFor(inventoryDb)
    .WaitFor(rabbitMq);

var orderService = builder
    .AddProject<Projects.OrderService>("orderservice")
    .WithHttpHealthCheck("/health")
    .WithReference(rabbitMq)
    .WithReference(orderDb)
     .WithReference(inventoryService)
     .WithReference(seq)
    .WaitFor(rabbitMq)
    .WaitFor(orderDb)
    .WaitFor(inventoryService);



var mvcAPP = builder.AddProject<Projects.MVCApp>("mvcapp")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(catalogService)
    .WithReference(identityService)
    .WithReference(seq)
    .WaitFor(catalogService)
    .WaitFor(identityService);



var apiGateway = builder
   .AddProject<Projects.ApiGateway>("apigateway")
   .WithReference(catalogService)
   .WithReference(identityService)
   .WithReference(orderService)
   .WithReference(inventoryService)
   .WithReference(seq);


builder.Build().Run();
