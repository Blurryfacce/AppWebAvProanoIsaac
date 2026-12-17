using Microsoft.AspNetCore.Http.HttpResults;
using MicroserviceSongV5.Contracts;
using MicroserviceSongV5.Models;
using MicroserviceSongV5.Repositories;

namespace MicroserviceSongV5.Endpoints;

/// <summary>
/// Endpoints CRUD de canciones. En Minimal API cumplen el papel de la clase controladora.
/// </summary>
public static class SongEndpoints
{
    public static IEndpointRouteBuilder MapSongEndpoints(this IEndpointRouteBuilder app)
    {
        // MapGroup evita repetir el prefijo /api/songs en cada ruta
        var group = app.MapGroup("/api/songs").WithTags("Songs");

        group.MapGet("/", GetAll).WithName("GetSongs").WithSummary("Lista todas las canciones");
        group.MapGet("/{id:int}", GetById).WithName("GetSongById").WithSummary("Obtiene una canción por su Id");
        group.MapPost("/", Create).WithName("CreateSong").WithSummary("Crea una canción").ProducesValidationProblem();
        group.MapPut("/{id:int}", Update).WithName("UpdateSong").WithSummary("Actualiza una canción").ProducesValidationProblem();
        group.MapDelete("/{id:int}", Delete).WithName("DeleteSong").WithSummary("Elimina una canción");

        return app;
    }

    // ISongRepository se resuelve desde el contenedor de dependencias en cada solicitud
    private static async Task<Ok<List<Song>>> GetAll(ISongRepository repository, CancellationToken cancellationToken) =>
        TypedResults.Ok(await repository.GetAllAsync(cancellationToken));

    private static async Task<Results<Ok<Song>, NotFound>> GetById(
        int id, ISongRepository repository, CancellationToken cancellationToken)
    {
        Song? song = await repository.GetByIdAsync(id, cancellationToken);
        return song is null ? TypedResults.NotFound() : TypedResults.Ok(song);
    }

    private static async Task<CreatedAtRoute<Song>> Create(
        SongRequest request, ISongRepository repository, CancellationToken cancellationToken)
    {
        Song song = await repository.AddAsync(
            new Song { Name = request.Name, Path = request.Path, Plays = request.Plays }, cancellationToken);

        // 201 Created con la cabecera Location apuntando a la nueva canción
        return TypedResults.CreatedAtRoute(song, "GetSongById", new { id = song.Id });
    }

    private static async Task<Results<NoContent, NotFound>> Update(
        int id, SongRequest request, ISongRepository repository, CancellationToken cancellationToken)
    {
        bool updated = await repository.UpdateAsync(
            new Song { Id = id, Name = request.Name, Path = request.Path, Plays = request.Plays }, cancellationToken);
        return updated ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    private static async Task<Results<NoContent, NotFound>> Delete(
        int id, ISongRepository repository, CancellationToken cancellationToken) =>
        await repository.DeleteAsync(id, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound();
}
