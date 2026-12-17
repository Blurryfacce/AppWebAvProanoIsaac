using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.Contracts;

/// <summary>
/// Datos que envía el cliente para crear o actualizar una canción.
/// No incluye el Id: en CREATE lo genera SQL Server y en UPDATE llega por la ruta.
/// </summary>
public class SongRequest
{
    // Las longitudes coinciden con varchar(50) y varchar(255) de TBL_SONG
    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string Path { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int? Plays { get; set; }
}
