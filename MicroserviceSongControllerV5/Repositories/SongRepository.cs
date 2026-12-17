using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

/// <summary>
/// Implementación del repositorio con Entity Framework Core.
/// El DbContext llega por inyección de dependencias.
/// </summary>
public class SongRepository(SongDbContext context) : ISongRepository
{
    public Task<List<Song>> GetAllAsync(CancellationToken cancellationToken = default) =>
        // AsNoTracking: solo lectura, EF no necesita rastrear cambios
        context.Songs.AsNoTracking().OrderBy(s => s.Id).ToListAsync(cancellationToken);

    public Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Songs.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task<Song> AddAsync(Song song, CancellationToken cancellationToken = default)
    {
        context.Songs.Add(song);
        // Después de guardar, EF llena song.Id con el IDENTITY generado
        await context.SaveChangesAsync(cancellationToken);
        return song;
    }

    public async Task<bool> UpdateAsync(Song song, CancellationToken cancellationToken = default)
    {
        // Ejecuta un solo UPDATE ... WHERE ID_SONG = @id, sin consultar antes la fila
        int rows = await context.Songs
            .Where(s => s.Id == song.Id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(s => s.Name, song.Name)
                .SetProperty(s => s.Path, song.Path)
                .SetProperty(s => s.Plays, song.Plays), cancellationToken);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        int rows = await context.Songs
            .Where(s => s.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
        return rows > 0;
    }
}
