using Microsoft.EntityFrameworkCore;
using ToolsApi.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ToolsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ToolsDb")));

var app = builder.Build();

app.MapGet("/health", () => "OK");
app.MapGet("/tools", async (ToolsDbContext db) => await db.Tools.ToListAsync());
app.MapPost("/tools", async (Tool tool, ToolsDbContext db) =>
{
    db.Tools.Add(tool);
    await db.SaveChangesAsync();
    return Results.Created($"/tools/{tool.Id}", tool);
});
app.MapGet("/tools/{id}", async (int id, ToolsDbContext db) =>
    await db.Tools.FindAsync(id) is Tool tool
        ? Results.Ok(tool)
        : Results.NotFound());
app.Run();