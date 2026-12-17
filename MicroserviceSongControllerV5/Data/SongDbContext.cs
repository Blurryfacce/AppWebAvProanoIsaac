using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Data;

/// <summary>
/// Contexto de Entity Framework Core para la base BDD_PoliMusic_Song.
/// </summary>
public class SongDbContext(DbContextOptions<SongDbContext> options) : DbContext(options)
{
    public DbSet<Song> Songs => Set<Song>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // La tabla ya existe, por eso se mapea cada propiedad a su columna real
        modelBuilder.Entity<Song>(entity =>
        {
            entity.ToTable("TBL_SONG");
            entity.HasKey(s => s.Id).HasName("PK_TBL_SONG");

            entity.Property(s => s.Id).HasColumnName("ID_SONG").ValueGeneratedOnAdd();
            entity.Property(s => s.Name).HasColumnName("SONG_NAME").HasMaxLength(50).IsUnicode(false).IsRequired();
            entity.Property(s => s.Path).HasColumnName("SONG_PATH").HasMaxLength(255).IsUnicode(false).IsRequired();
            entity.Property(s => s.Plays).HasColumnName("PLAYS");
        });
    }
}
