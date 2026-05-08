using CinemaWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaWebApi.Data;

public class CinemaDbContext : DbContext
{
    public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options)
    {
    }

    public DbSet<Regista> Registi => Set<Regista>();
    public DbSet<Film> Film => Set<Film>();
    public DbSet<Cinema> Cinemas => Set<Cinema>();
    public DbSet<Proiezione> Proiezioni => Set<Proiezione>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Regista>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Nome).IsRequired().HasMaxLength(100);
            entity.Property(r => r.Cognome).IsRequired().HasMaxLength(100);
            entity.Property(r => r.Nazionalita).HasMaxLength(100);
        });

        modelBuilder.Entity<Film>(entity =>
        {
            entity.HasKey(f => f.Id);
            entity.Property(f => f.Titolo).IsRequired().HasMaxLength(200);
            entity.Property(f => f.CopertinaPath).HasMaxLength(500);
            entity.Property(f => f.FilmatoPath).HasMaxLength(500);

            entity.HasOne(f => f.Regista)
                  .WithMany(r => r.Film)
                  .HasForeignKey(f => f.RegistaId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cinema>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nome).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Indirizzo).IsRequired().HasMaxLength(300);
            entity.Property(c => c.Citta).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Proiezione>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.HasOne(p => p.Cinema)
                  .WithMany(c => c.Proiezioni)
                  .HasForeignKey(p => p.CinemaId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.Film)
                  .WithMany(f => f.Proiezioni)
                  .HasForeignKey(p => p.FilmId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(p => new { p.CinemaId, p.FilmId, p.Data, p.Ora })
                  .IsUnique();
        });
    }
}
