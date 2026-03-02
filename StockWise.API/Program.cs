using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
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

// CONFIGURACIÓN INICIAL DEL LOG
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .WriteTo.Console()
    .WriteTo.File("logs/stockwise_log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Iniciando la API de StockWise...");

    var builder = WebApplication.CreateBuilder(args);

    // INDICAR A LA APP QUE USE SERILOG
    builder.Host.UseSerilog();

    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

    // CONFIGURACIÓN DE LA BASE DE DATOS (EF Core) REDIRIGIENDO LAS MIGRACIONES A LA CAPA DE INFRASTRUCTURE  
    builder.Services.AddDbContext<StockWiseDbContext>(options =>
        options.UseSqlServer(connectionString, b =>
            b.MigrationsAssembly("StockWise.Infrastructure")));

    // Registrar AutoMapper usando el método de extensión
    builder.Services.AddAutoMapper(cfg => { cfg.AddProfile<MappingProfile>(); });

    // REGISTRO DE SERVICIOS Y REPOSITORIOS EN EL CONTENEDOR DE DEPENDENCIAS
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

    // REGISTRO DE LOS HANDLERS DE MEDIATR
    builder.Services.AddMediatR(cfg =>
        cfg.RegisterServicesFromAssembly(typeof(LoginRequest).Assembly));


    // USAMOS EL BLOQUE DE CONFIGURACIÓN PARA REGISTRAR LOS SERVICIOS
    builder.Services.AddControllers(options =>
    {
        // Agregar el filtro globalmente para validar IDs positivos en todas las acciones que tengan un parámetro 'id'
        // Aquí irían filtros u opciones si las necesitáramos en el futuro
    });

    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();

    // CONFIGURACIÓN DE SWAGGER PARA JWT (Incluyendo los XML de comentarios)
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new() { Title = "StockWise API", Version = "v1" });
        var apiXmlPath = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
        if (File.Exists(apiXmlPath)) { c.IncludeXmlComments(apiXmlPath, includeControllerXmlComments: true); }
        var appXmlPath = Path.Combine(AppContext.BaseDirectory, "StockWise.Application.xml");
        if (File.Exists(appXmlPath)) { c.IncludeXmlComments(appXmlPath); }

        c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Description = "JWT Authorization header using the Bearer scheme.",
            Name = "Authorization",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });
        c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement { { new Microsoft.OpenApi.Models.OpenApiSecurityScheme { Reference = new Microsoft.OpenApi.Models.OpenApiReference { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() } });
    });

    // CONFIGURACIÓN DE AUTENTICACIÓN JWT
    // 1. Configurar los Esquemas por Defecto
    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })

    // Configurar el Middleware de Autenticación para que se ejecute en el pipeline (en app.UseAuthentication() más adelante)
    // Nota: El orden de los middlewares es crucial. app.UseAuthentication() debe ir antes de app.UseAuthorization()
    // y ambos deben ir antes de app.MapControllers().
    // Configurar cómo validar el Token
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

    builder.Services.AddCors(options => {
        options.AddPolicy("AllowReactApp", policy => policy.WithOrigins("http://localhost:5173").AllowAnyMethod().AllowAnyHeader());
    });

    var app = builder.Build();

    // --- CONFIGURACIÓN DEL PIPELINE ---

    // REGISTRO AUTOMÁTICO DE CADA PETICIÓN HTTP
    app.UseSerilogRequestLogging();

    app.UseCors("AllowReactApp");

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();          // middleware para redirigir HTTP a HTTPS
    app.UseCustomExceptionHandler();    // middleware de errores
    app.UseAuthentication();            // middleware de autenticación (debe ir antes de UseAuthorization)
    app.UseAuthorization();             // middleware de autorización
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "La aplicación falló inesperadamente");
}
finally
{
    Log.CloseAndFlush(); // LIMPIEZA FINAL
}


