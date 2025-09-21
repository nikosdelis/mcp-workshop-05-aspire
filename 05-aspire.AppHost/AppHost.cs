var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects._05_aspire_Calculator>("calc-mcp")
    .WithExternalHttpEndpoints();

builder.Build().Run();
