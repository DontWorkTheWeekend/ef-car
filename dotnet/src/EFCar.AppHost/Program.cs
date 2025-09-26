var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter("postgres-password", "postgres");
var postgres = builder.AddPostgres("postgres", port: 5432, password: postgresPassword)
    .WithDataVolume();

var postgresdb = postgres.AddDatabase("ef-car-local");

builder.AddProject<Projects.EFCar_ApiService>("apiservice")
    .WithReference(postgresdb)
    .WaitFor(postgresdb);

builder.Build().Run();