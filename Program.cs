using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("OuvilivroContext") ?? throw new InvalidOperationException("Connection string 'OuvilivroContext' not found.");

builder.Services.AddDbContext<OuvilivroContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddControllersWithViews();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllerRoute(name: "default", pattern:"{controller=Livros}/{action=Index}/{id?}");

app.MapGet("/", () => Results.Ok(new { status = "ok" })); //TODO adicionar versão e melhorar /
app.Run();
