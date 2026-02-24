using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StockWise.API.Extensions;
using StockWise.API.Filters;
using StockWise.Application.Interfaces;
using StockWise.Application.Mappers;
using StockWise.Application.Services;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;
using StockWise.Infrastructure.Persistence;
using StockWise.Infrastructure.Repositories;
using StockWise.Infrastructure.Security;
using System.Reflection;
using System.Text;
using LoginRequest = StockWise.Application.Features.Users.Commands.LoginRequest;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<StockWiseDbContext>(options =>
    options.UseSqlServer(connectionString, b =>
        b.MigrationsAssembly("StockWise.Infrastructure"))); // Redirigimos las migraciones

// Registrar AutoMapper manualmente
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MappingProfile>();
});

builder.Services.AddScoped<IJwtGenerator, JwtGenerator>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<ISupplierService, SupplierService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
builder.Services.AddScoped<IPurchaseService, PurchaseService>();

builder.Services.AddScoped<ValidatePositiveIdFilter>();

// Esta línea le dice a MediatR: "Mira en el proyecto donde está definido
// LoginRequest y registra todos los Handlers que encuentres"
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(LoginRequest).Assembly));


// Usamos el bloque de configuración para registrar los servicios
builder.Services.AddControllers(options =>
{
    // Aquí irían filtros u opciones si las necesitáramos en el futuro
    // (Antes estaban los comentarios del ValidateModelFilter)
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

// Configuración de Swagger para JWT
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "StockWise API", Version = "v1" });

    // PASO CRUCIAL: Incluir comentarios XML para los DTOs y métodos
    var apiXmlPath = Path.Combine(AppContext.BaseDirectory,
                                    $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");

    if (File.Exists(apiXmlPath))
    {
        c.IncludeXmlComments(apiXmlPath, includeControllerXmlComments: true);
    }

    // PASO 2: Incluir el XML de la capa de DTOs (StockWise.Application)
    // Asume que el nombre de la asamblea de DTOs es StockWise.Application
    var appXmlPath = Path.Combine(AppContext.BaseDirectory, "StockWise.Application.xml");

    if (File.Exists(appXmlPath))
    {
        c.IncludeXmlComments(appXmlPath);
    }
    // Definimos el esquema de seguridad (JWT)
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});



// 1. Configurar los Esquemas por Defecto
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})

// 2. Configurar cómo validar el Token
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// En Program.cs de tu Web API
builder.Services.AddCors(options => {
    options.AddPolicy("AllowReactApp",
        policy => policy.WithOrigins("http://localhost:5173") // URL de tu React
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowReactApp"); // Debe ir antes de app.MapControllers()

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// REGISTRO DEL MIDDLEWARE PERSONALIZADO 
app.UseCustomExceptionHandler();

// Autenticación ¿Quién eres?
app.UseAuthentication();
// Autorización ¿Qué puedes hacer?
app.UseAuthorization();   

app.MapControllers();

app.Run();


