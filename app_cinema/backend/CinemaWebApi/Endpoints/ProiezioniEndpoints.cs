using CinemaWebApi.Data;
using CinemaWebApi.DTOs;
using CinemaWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaWebApi.Endpoints;

public static class ProiezioniEndpoints
{
    public static RouteGroupBuilder MapProiezioniEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (CinemaDbContext db, int page = 1, int pageSize = 10) =>
        {
            var query = db.Proiezioni.AsNoTracking();

            var total = await query.CountAsync();
            var proiezioni = await query
                .OrderBy(p => p.Data)
                .ThenBy(p => p.Ora)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProiezioneDTO
                {
                    Id = p.Id,
                    CinemaId = p.CinemaId,
                    CinemaNome = p.Cinema.Nome,
                    FilmId = p.FilmId,
                    FilmTitolo = p.Film.Titolo,
                    Data = p.Data,
                    Ora = p.Ora
                })
                .ToListAsync();

            return Results.Ok(new { total, page, pageSize, data = proiezioni });
        });

        group.MapGet("/{id:int}", async (CinemaDbContext db, int id) =>
        {
            var p = await db.Proiezioni
                .AsNoTracking()
                .Include(p => p.Cinema)
                .Include(p => p.Film)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (p is null) return Results.NotFound();

            return Results.Ok(new ProiezioneDTO
            {
                Id = p.Id,
                CinemaId = p.CinemaId,
                CinemaNome = p.Cinema.Nome,
                FilmId = p.FilmId,
                FilmTitolo = p.Film.Titolo,
                Data = p.Data,
                Ora = p.Ora
            });
        });

        group.MapPost("/", async (CinemaDbContext db, DatiProiezioneDTO dto) =>
        {
            var cinema = await db.Cinemas.FindAsync(dto.CinemaId);
            if (cinema is null)
                return Results.BadRequest(new { error = "Cinema non trovato" });

            var film = await db.Film.FindAsync(dto.FilmId);
            if (film is null)
                return Results.BadRequest(new { error = "Film non trovato" });

            var exists = await db.Proiezioni.AnyAsync(p =>
                p.CinemaId == dto.CinemaId &&
                p.FilmId == dto.FilmId &&
                p.Data == dto.Data &&
                p.Ora == dto.Ora);

            if (exists)
                return Results.Conflict(new { error = "Esiste gia' una proiezione con gli stessi dati" });

            var proiezione = new Proiezione
            {
                CinemaId = dto.CinemaId,
                FilmId = dto.FilmId,
                Data = dto.Data,
                Ora = dto.Ora
            };

            db.Proiezioni.Add(proiezione);
            await db.SaveChangesAsync();

            return Results.Created($"/proiezioni/{proiezione.Id}", new ProiezioneDTO
            {
                Id = proiezione.Id,
                CinemaId = proiezione.CinemaId,
                FilmId = proiezione.FilmId,
                Data = proiezione.Data,
                Ora = proiezione.Ora
            });
        });

        group.MapPut("/{id:int}", async (CinemaDbContext db, int id, DatiProiezioneDTO dto) =>
        {
            var proiezione = await db.Proiezioni.FindAsync(id);
            if (proiezione is null) return Results.NotFound();

            var cinema = await db.Cinemas.FindAsync(dto.CinemaId);
            if (cinema is null)
                return Results.BadRequest(new { error = "Cinema non trovato" });

            var film = await db.Film.FindAsync(dto.FilmId);
            if (film is null)
                return Results.BadRequest(new { error = "Film non trovato" });

            var exists = await db.Proiezioni.AnyAsync(p =>
                p.Id != id &&
                p.CinemaId == dto.CinemaId &&
                p.FilmId == dto.FilmId &&
                p.Data == dto.Data &&
                p.Ora == dto.Ora);

            if (exists)
                return Results.Conflict(new { error = "Esiste gia' una proiezione con gli stessi dati" });

            proiezione.CinemaId = dto.CinemaId;
            proiezione.FilmId = dto.FilmId;
            proiezione.Data = dto.Data;
            proiezione.Ora = dto.Ora;

            await db.SaveChangesAsync();

            return Results.Ok(new ProiezioneDTO
            {
                Id = proiezione.Id,
                CinemaId = proiezione.CinemaId,
                FilmId = proiezione.FilmId,
                Data = proiezione.Data,
                Ora = proiezione.Ora
            });
        });

        group.MapDelete("/{id:int}", async (CinemaDbContext db, int id) =>
        {
            var proiezione = await db.Proiezioni.FindAsync(id);
            if (proiezione is null) return Results.NotFound();

            db.Proiezioni.Remove(proiezione);
            await db.SaveChangesAsync();

            return Results.NoContent();
        });

        return group;
    }
}
