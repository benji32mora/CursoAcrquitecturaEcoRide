using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sql-server")
                .WithHostPort(1434)
                .WithDataVolume("EcoRideDataVolume")
                .WithLifetime(ContainerLifetime.Persistent);

var tripDB = sqlServer.AddDatabase("EcoRideSqlDb");

//var cosmosDB = builder.AddAzureCosmosDB("cosmos-server")
//                      .AddCosmosDatabase("EcoRideNoSqlDb");

var mongoDb = builder.AddMongoDB("mongo-server");
var cosmosNoSqlDB = mongoDb.AddDatabase("EcoRideNoSqlDb");

var redisCache = builder.AddRedis("ecoride-cache");

builder.AddProject<Projects.EcoRide_Api>("ecoride-api")
    .WithReference(tripDB)
    .WithReference(cosmosNoSqlDB)
    .WithReference(redisCache);

builder.Build().Run();

