var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// The buyer endpoints (receive, failure modes, HMAC check, duplicate report) arrive in M2.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
