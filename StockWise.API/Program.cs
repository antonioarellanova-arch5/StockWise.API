using Microsoft.EntityFrameworkCore;
using StockWise.Infrastructure.Persistence;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Obtener cadena de conexión de appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Registrar el DbContext
//builder.Services.AddDbContext<StockWiseDbContext>(options =>
//    options.UseSqlServer(connectionString));

// StockWise.API/Program.cs

builder.Services.AddDbContext<StockWiseDbContext>(options =>
    options.UseSqlServer(connectionString, b =>
        b.MigrationsAssembly("StockWise.Infrastructure"))); // Redirigimos las migraciones


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


