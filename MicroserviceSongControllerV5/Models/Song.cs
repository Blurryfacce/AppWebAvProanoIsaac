namespace MicroserviceSongControllerV5.Models;

/// <summary>
/// Entidad que representa una fila de la tabla TBL_SONG.
/// El mapeo a columnas está en SongDbContext.
/// </summary>
public class Song
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    // PLAYS admite NULL en la base de datos
    public int? Plays { get; set; }
}
