using Microsoft.EntityFrameworkCore;
using Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<NpmDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("NpmDBConnection"),
        b => b.MigrationsAssembly("Repositories")));

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
