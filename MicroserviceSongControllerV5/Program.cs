using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Habilita el uso de controladores
builder.Services.AddControllers();

// Documento OpenAPI que consume Swagger UI
builder.Services.AddOpenApi();

// DbContext con la cadena de conexión de appsettings.json
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SongDatabase")));

// Una instancia del repositorio por solicitud; el controlador la recibe por constructor
builder.Services.AddScoped<ISongRepository, SongRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // /openapi/v1.json
    app.UseSwaggerUI(options =>     // /swagger
        options.SwaggerEndpoint("/openapi/v1.json", "MicroserviceSongControllerV5"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Asigna las rutas declaradas en los controladores
app.MapControllers();

app.Run();
