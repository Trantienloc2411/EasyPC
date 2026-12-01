var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var db = postgres.AddDatabase("easypcdb");


builder.AddDotnetProject("api", "../EasyPC.Api/EasyPC.Api.csproj")
    .WithReference(db)
    .WaitFor(db);

builder.Build().Run();
