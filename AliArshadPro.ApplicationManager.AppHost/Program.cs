using Aspire.Hosting.JavaScript;

var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache")
    .WithDataVolume("manager-cache-vol", isReadOnly: false)
    .WithPersistence(
        interval: TimeSpan.FromMinutes(5),
        keysChangedThreshold: 100)
    .WithRedisInsight();

var seq = builder.AddSeq("seq")
    .WithDataVolume("manager-seq-vol")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithEnvironment("ACCEPT_EULA", "Y");

var postgres = builder
    .AddPostgres("manager-pg")
    .WithDataVolume("manager-pg-db-vol", isReadOnly: false)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgAdmin(pga => pga.WithHostPort(5050).WithImageTag("latest"));

var databaseName = "managerdb";

var managerDb = postgres.AddDatabase(databaseName);

var apiService = builder.AddProject<Projects.AliArshadPro_ApplicationManager_Api>("manager-main-api")
    .WithReference(cache)
    .WaitFor(cache)
    .WithReference(seq)
    .WaitFor(seq)
    .WithReference(managerDb)
    .WaitFor(managerDb)
    .WithExternalHttpEndpoints();

builder.AddProject<Projects.AliArshadPro_ApplicationManager_MigrationService>("manager-migrations")
    .WithReference(managerDb)
    .WaitFor(managerDb)
    .WithReference(apiService)
    .WaitFor(apiService);

var gateway = builder.AddProject<Projects.AliArshadPro_ApplicationManager_ApiGateway>("manager-api-gateway")
    .WithReference(cache)
    .WaitFor(cache)
    .WithReference(seq)
    .WaitFor(seq)
    .WithReference(managerDb)
    .WaitFor(managerDb)
    .WithReference(apiService)
    .WaitFor(apiService)
    .WithExternalHttpEndpoints();

builder.AddProject<Projects.AliArshadPro_ApplicationManager_Blazor>("manager-blazor")
    .WithReference(gateway)
    .WaitFor(gateway)
    .WithReference(cache);

//builder.AddJavaScriptApp("manager-web", "../AliArshadPro.ApplicationManager.Web")
//    .WithReference(gateway)
//    .WaitFor(gateway)
//    .WithReference(cache)
//    .WithAnnotation(new JavaScriptPackageManagerAnnotation("bun", runScriptCommand: "run", cacheMount: "/root/.bun")
//    {
//        PackageFilesPatterns =
//        {
//            new CopyFilePattern("package.json", "./"),
//            new CopyFilePattern("bun.lock", "./")
//        }
//    })
//    .WithAnnotation(new JavaScriptInstallCommandAnnotation(["install"]))
//    .WithHttpEndpoint(port: 8000, env: "PORT")
//    .PublishAsDockerFile();

builder.Build().Run();
