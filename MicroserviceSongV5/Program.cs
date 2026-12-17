using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Endpoints;
using MicroserviceSongV5.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Documento OpenAPI que consume Swagger UI
builder.Services.AddOpenApi();

// Valida los DataAnnotations de SongRequest y responde 400 si no se cumplen
builder.Services.AddValidation();

// DbContext con la cadena de conexión de appsettings.json
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SongDatabase")));

// Una instancia del repositorio por cada solicitud HTTP
builder.Services.AddScoped<ISongRepository, SongRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // /openapi/v1.json
    app.UseSwaggerUI(options =>     // /swagger
        options.SwaggerEndpoint("/openapi/v1.json", "MicroserviceSongV5"));
}

app.UseHttpsRedirection();

app.MapSongEndpoints();

app.Run();
