using Aplication.Mapping;
using Aplication.UseCases;
using Domain.Interfaces;
using Infraestructure.Data;
using Infraestructure.Repositorios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// --- CORS: política permisiva para desarrollo ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// Connection string
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("Infraestructure")));

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// Repositorios

builder.Services.AddScoped<IPersona, PersonaRepositorio>();
builder.Services.AddScoped<ICliente, ClienteRepositorio>();
builder.Services.AddScoped<IVendedor, VendedorRepositorio>();
builder.Services.AddScoped<IProducto, ProductoRepositorio>();
builder.Services.AddScoped<ISerie, SerieRepositorio>();
builder.Services.AddScoped<IVenta, VentaRepositorio>();

// Casos de Uso

builder.Services.AddScoped<CrearPersona>();
builder.Services.AddScoped<CrearCliente>();
builder.Services.AddScoped<CrearVendedor>();
builder.Services.AddScoped<CrearProducto>();
builder.Services.AddScoped<CrearSerie>();
builder.Services.AddScoped<CrearVenta>();

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Biblioteca y Ventas v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();