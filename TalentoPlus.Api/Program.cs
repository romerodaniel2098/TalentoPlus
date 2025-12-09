using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.SwaggerGen;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Application.Services;
using TalentoPlus.Domain.Interfaces;
using System.Text;
using TalentoPlus.Infrastructure.Auth;
using TalentoPlus.Infrastructure.Email;
using TalentoPlus.Infrastructure.Pdf;
using TalentoPlus.Infrastructure.Persistence;
using TalentoPlus.Infrastructure.Repositories;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// =====================
// Configuración de la Base de Datos (MySQL)
// =====================

string dbHost = builder.Configuration.GetValue<string>("Database:Host") ?? "localhost";
string dbPort = builder.Configuration.GetValue<string>("Database:Port") ?? "3306";
string dbName = builder.Configuration.GetValue<string>("Database:Name") ?? "talentoplus";
string dbUser = builder.Configuration.GetValue<string>("Database:User") ?? "root";
string dbPass = builder.Configuration.GetValue<string>("Database:Password") ?? "Labnampp123.";

var conn = $"Server={dbHost};Port={dbPort};Database={dbName};User={dbUser};Password={dbPass};" +
           $"SslMode=Required;AllowPublicKeyRetrieval=True;";

// Configuración del DbContext para MySQL
builder.Services.AddDbContext<TalentoPlusDbContext>(opt =>
{
    opt.UseMySql(
        conn,
        new MySqlServerVersion(new Version(8, 0, 36)),
        mySqlOptions => mySqlOptions.EnableRetryOnFailure()
    );
});

// =====================
// Inyección de Dependencias (DI) para Repositorios y Servicios
// =====================

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();

builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IEmployeeAuthService, EmployeeAuthService>();

// Infraestructura
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddScoped<IPdfService, QuestPdfService>();

// =====================
// Configuración de JWT
// =====================

var jwtKey = builder.Configuration.GetValue<string>("Jwt:Key") ?? "dev_key_dev_key_dev_key_dev_key_123456";
var jwtIssuer = builder.Configuration.GetValue<string>("Jwt:Issuer") ?? "TalentoPlus.Api";
var jwtAudience = builder.Configuration.GetValue<string>("Jwt:Audience") ?? "TalentoPlus.Client";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// =====================
// Configuración de MVC y Swagger
// =====================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configuración de Swagger para la documentación y autenticación
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "TalentoPlus API",
        Version = "v1"
    });

    // Agregar la definición de seguridad para Swagger
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Escribe: Bearer {tu_token}"
    });

    // Requerir el token en las peticiones a la API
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
            new string[] { }
        }
    });
});

var app = builder.Build();

// Activar Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TalentoPlus API v1");
    c.RoutePrefix = "swagger"; 
});

// Habilitar la autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

// Mapear los controladores
app.MapControllers();

// Ejecutar la aplicación
app.Run();

// Útil para pruebas de integración
public partial class Program { }
