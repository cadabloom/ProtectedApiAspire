var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.ProtectedApiAspire>("protectedapiaspire");

builder.Build().Run();
