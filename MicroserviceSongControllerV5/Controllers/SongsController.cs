using Microsoft.AspNetCore.Mvc;
using MicroserviceSongControllerV5.Contracts;
using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Repositories;

namespace MicroserviceSongControllerV5.Controllers;

/// <summary>
/// Controlador CRUD de canciones. [ApiController] valida SongRequest
/// y responde 400 automáticamente si los datos no son válidos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SongsController(ISongRepository repository) : ControllerBase
{
    // GET api/songs
    [HttpGet]
    [EndpointSummary("Lista todas las canciones")]
    [ProducesResponseType<List<Song>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<Song>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await repository.GetAllAsync(cancellationToken));

    // GET api/songs/{id}
    [HttpGet("{id:int}")]
    [EndpointSummary("Obtiene una canción por su Id")]
    [ProducesResponseType<Song>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Song>> GetById(int id, CancellationToken cancellationToken)
    {
        Song? song = await repository.GetByIdAsync(id, cancellationToken);
        return song is null ? NotFound() : Ok(song);
    }

    // POST api/songs
    [HttpPost]
    [EndpointSummary("Crea una canción")]
    [ProducesResponseType<Song>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Song>> Create(SongRequest request, CancellationToken cancellationToken)
    {
        Song song = await repository.AddAsync(
            new Song { Name = request.Name, Path = request.Path, Plays = request.Plays }, cancellationToken);

        // 201 Created con la cabecera Location apuntando a la nueva canción
        return CreatedAtAction(nameof(GetById), new { id = song.Id }, song);
    }

    // PUT api/songs/{id}
    [HttpPut("{id:int}")]
    [EndpointSummary("Actualiza una canción")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, SongRequest request, CancellationToken cancellationToken)
    {
        bool updated = await repository.UpdateAsync(
            new Song { Id = id, Name = request.Name, Path = request.Path, Plays = request.Plays }, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    // DELETE api/songs/{id}
    [HttpDelete("{id:int}")]
    [EndpointSummary("Elimina una canción")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        await repository.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
