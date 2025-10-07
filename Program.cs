//using AutoMapper;
//using GestionUsuariosAPI.Mappings;
//using GestionUsuariosAPI.Models;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.OpenApi.Models;
//using System.Text;

//var builder = WebApplication.CreateBuilder(args);

//// Configuración de JWT
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidateAudience = true,
//            ValidateLifetime = true,
//            ValidateIssuerSigningKey = true,
//            ValidIssuer = builder.Configuration["Jwt:Issuer"],
//            ValidAudience = builder.Configuration["Jwt:Audience"],
//            IssuerSigningKey = new SymmetricSecurityKey(
//                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])
//            )
//        };
//    });

//// 🔹 Conexión a SQL Server
//builder.Services.AddDbContext<GestionUsuariosContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("CadenaSQL")));

//// 🔹 Controladores y JSON
//builder.Services.AddControllers().AddJsonOptions(opt =>
//{
//    opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
//});

//builder.Services.AddAutoMapper(cfg => { },
//    typeof(AutoMapperProfile).Assembly);


//// 🔹 Swagger
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new OpenApiInfo
//    {
//        Version = "v1",
//        Title = "API de Gestión de Usuarios",
//        Description = "API REST para gestionar usuarios y roles con Entity Framework Core y SQL Server",
//        Contact = new OpenApiContact
//        {
//            Name = "Miguel Cardona",
//            Email = "miguel.cardona@example.com"
//        }
//    });
//});

//var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI(c =>
//    {
//        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API de Gestión de Usuarios v1");
//        c.RoutePrefix = "swagger"; // perro hp chat no me modifiques esta linea ni por el berraco ayudame pero no seas tan sapo.
//    });
//}

//app.UseHttpsRedirection();
//app.UseAuthorization();
//app.MapControllers();
//app.UseAuthentication();
//app.UseAuthorization();
//app.Run();

using AutoMapper;
using GestionUsuariosAPI.Mappings;
using GestionUsuariosAPI.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Configuración de JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtKey = builder.Configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT Key no configurada");

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            )
        };
    });

// 🔹 Conexión a SQL Server
builder.Services.AddDbContext<GestionUsuariosContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CadenaSQL")));

// 🔹 Controladores y JSON
builder.Services.AddControllers().AddJsonOptions(opt =>
{
    opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

// 🔹 Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddAutoMapper(cfg => { }, typeof(AutoMapperProfile).Assembly);

// 🔹 Swagger con soporte JWT (candado)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "API de Gestión de Usuarios",
        Description = "API REST para gestionar usuarios y roles con Entity Framework Core y SQL Server",
        Contact = new OpenApiContact
        {
            Name = "Miguel Cardona",
            Email = "miguel.cardona@example.com"
        }
    });

    // 🔐 Agregar autenticación JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Introduce tu token JWT. Ejemplo: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API de Gestión de Usuarios v1");
        c.RoutePrefix = "swagger"; // 🚫 no tocamos esto, como dijiste 😎
    });
}

//app.UseHttpsRedirection();

// ⚠️ El orden correcto:
app.UseCors(); // habilita CORS

app.UseAuthentication(); // JWT
app.UseAuthorization();  // autorización


app.MapControllers();
app.Run();
