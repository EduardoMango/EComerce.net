using System.Data;
using System.Text;
using ECommerce.auth;
using ECommerce.categories;
using ECommerce.products;
using ECommerce.users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Npgsql;

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

var builder = WebApplication.CreateBuilder(args);
// Hace que Dapper entienda que category_id mapea a CategoryId en el constructor del record
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

// 1. Obtener la cadena de conexión del appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. Registrar la conexión en el contenedor de dependencias
// Usamos AddScoped para que se cree una conexión por cada petición HTTP y se cierre al terminar
builder.Services.AddScoped<IDbConnection>(sp => new NpgsqlConnection(connectionString));

//Agregar Repositorios y servicios
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<UserRepository>();

builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<AuthService>();

builder.Services.AddScoped<JwtProvider>();


// CONFIG DE SEGURIDAD JWT
// 1. Obtener los valores del JSON
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["Secret"]!;

// 2. Configurar Autenticación
builder.Services.AddAuthentication(options =>
    {
        // Le decimos que por defecto busque tokens tipo "Bearer" (JWT)
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        // Definimos las reglas de validación del token
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true, // Que no haya expirado
            ValidateIssuerSigningKey = true, // Validar la firma
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });

// 3. Configurar Autorización básica
builder.Services.AddAuthorization();

var app = builder.Build();

// SECURITY MIDDLEWARE
app.UseAuthentication(); 
app.UseAuthorization();  

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapProductEndpoints();
app.MapCategoryEndpoints();
app.MapUserEndpoints();
app.MapAuthEndpoints();

app.Run();
