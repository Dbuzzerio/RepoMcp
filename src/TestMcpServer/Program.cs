using Microsoft.AspNetCore.Http.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<JsonOptions>(opts =>
{
    opts.SerializerOptions.PropertyNamingPolicy = null;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapGet("/", () => Results.Text("TestMcpServer running"));
}

app.MapGet("/testmcpserver/mcp", () => Results.Json(new
{
    message = "MCP server running",
    timestampUtc = DateTime.UtcNow
}));

app.Run();
