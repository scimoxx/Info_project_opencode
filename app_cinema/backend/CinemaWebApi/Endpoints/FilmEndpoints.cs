using CinemaWebApi.Data;
using CinemaWebApi.DTOs;
using CinemaWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaWebApi.Endpoints;

public static class FilmEndpoints
{
    public static RouteGroupBuilder MapFilmEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (CinemaDbContext db, int page = 1, int pageSize = 10) =>
        {
            var query = db.Film.AsNoTracking();

            var total = await query.CountAsync();
            var film = await query
                .OrderBy(f => f.Titolo)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(f => new FilmDTO
                {
                    Id = f.Id,
                    Titolo = f.Titolo,
                    DataProduzione = f.DataProduzione,
                    RegistaId = f.RegistaId,
                    RegistaNome = f.Regista.Cognome + " " + f.Regista.Nome,
                    Durata = f.Durata,
                    CopertinaPath = f.CopertinaPath,
                    FilmatoPath = f.FilmatoPath
                })
                .ToListAsync();

            return Results.Ok(new { total, page, pageSize, data = film });
        });

        group.MapGet("/{id:int}", async (CinemaDbContext db, int id) =>
        {
            var f = await db.Film
                .AsNoTracking()
                .Include(f => f.Regista)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (f is null) return Results.NotFound();

            return Results.Ok(new FilmDTO
            {
                Id = f.Id,
                Titolo = f.Titolo,
                DataProduzione = f.DataProduzione,
                RegistaId = f.RegistaId,
                RegistaNome = f.Regista.Cognome + " " + f.Regista.Nome,
                Durata = f.Durata,
                CopertinaPath = f.CopertinaPath,
                FilmatoPath = f.FilmatoPath
            });
        });

        group.MapPost("/", async (CinemaDbContext db, FilmDTO dto) =>
        {
            var regista = await db.Registi.FindAsync(dto.RegistaId);
            if (regista is null)
                return Results.BadRequest(new { error = "Regista non trovato" });

            var coverPath = string.IsNullOrWhiteSpace(dto.CopertinaPath)
                ? Environment.GetEnvironmentVariable("DEFAULT_COVER_IMAGE_PATH") ?? "/media/defaults/cover-default.jpg"
                : dto.CopertinaPath;

            var film = new Film
            {
                Titolo = dto.Titolo,
                DataProduzione = dto.DataProduzione,
                RegistaId = dto.RegistaId,
                Durata = dto.Durata,
                CopertinaPath = coverPath,
                FilmatoPath = dto.FilmatoPath
            };

            db.Film.Add(film);
            await db.SaveChangesAsync();

            return Results.Created($"/film/{film.Id}", new FilmDTO
            {
                Id = film.Id,
                Titolo = film.Titolo,
                DataProduzione = film.DataProduzione,
                RegistaId = film.RegistaId,
                Durata = film.Durata,
                CopertinaPath = film.CopertinaPath,
                FilmatoPath = film.FilmatoPath
            });
        });

        group.MapPut("/{id:int}", async (CinemaDbContext db, int id, FilmDTO dto) =>
        {
            var film = await db.Film.FindAsync(id);
            if (film is null) return Results.NotFound();

            var regista = await db.Registi.FindAsync(dto.RegistaId);
            if (regista is null)
                return Results.BadRequest(new { error = "Regista non trovato" });

            var coverPath = string.IsNullOrWhiteSpace(dto.CopertinaPath)
                ? Environment.GetEnvironmentVariable("DEFAULT_COVER_IMAGE_PATH") ?? "/media/defaults/cover-default.jpg"
                : dto.CopertinaPath;

            film.Titolo = dto.Titolo;
            film.DataProduzione = dto.DataProduzione;
            film.RegistaId = dto.RegistaId;
            film.Durata = dto.Durata;
            film.CopertinaPath = coverPath;
            film.FilmatoPath = dto.FilmatoPath;

            await db.SaveChangesAsync();

            return Results.Ok(new FilmDTO
            {
                Id = film.Id,
                Titolo = film.Titolo,
                DataProduzione = film.DataProduzione,
                RegistaId = film.RegistaId,
                Durata = film.Durata,
                CopertinaPath = film.CopertinaPath,
                FilmatoPath = film.FilmatoPath
            });
        });

        group.MapDelete("/{id:int}", async (CinemaDbContext db, int id) =>
        {
            var film = await db.Film.FindAsync(id);
            if (film is null) return Results.NotFound();

            db.Film.Remove(film);
            await db.SaveChangesAsync();

            return Results.NoContent();
        });

        return group;
    }
}
