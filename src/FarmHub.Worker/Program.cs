var builder = Host.CreateApplicationBuilder(args);

// The outbox dispatcher and the settlement scheduler are registered here in M2 and M3.

var host = builder.Build();
host.Run();
