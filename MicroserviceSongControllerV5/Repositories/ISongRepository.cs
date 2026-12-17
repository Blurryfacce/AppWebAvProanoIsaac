using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

/// <summary>
/// Operaciones CRUD sobre las canciones. La API depende de esta interfaz
/// y no de la implementación concreta.
/// </summary>
public interface ISongRepository
{
    Task<List<Song>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Song> AddAsync(Song song, CancellationToken cancellationToken = default);

    // Devuelven false cuando el Id no existe
    Task<bool> UpdateAsync(Song song, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
