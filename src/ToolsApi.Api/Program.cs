using Microsoft.EntityFrameworkCore;
using ToolsApi.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ToolsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ToolsDb")));

var app = builder.Build();

app.MapGet("/health", () => "OK");

app.Run();