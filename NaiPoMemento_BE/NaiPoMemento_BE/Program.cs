using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Models.AutoMapper;
using NaiPoMemento_BE.Middlewares;
using NaiPoMemento_BE.ServiceExtension;
using Repositories;
using Repositories.Implement;
using Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<NpmDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("NpmDBConnection"),
        b => b.MigrationsAssembly("Repositories")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddServiceExtensions();
builder.Services.AddSingleton<IMapper>(options =>
{
    var config = new MapperConfiguration(cfg =>
    {
        cfg.AddProfile<MappingProfile>();
    }, NullLoggerFactory.Instance);
    return config.CreateMapper();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseMiddleware<ResponseWrappingMiddleware>();

app.MapControllers();

app.Run();
