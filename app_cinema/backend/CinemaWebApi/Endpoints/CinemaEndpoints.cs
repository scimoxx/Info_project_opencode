using CinemaWebApi.Data;
using CinemaWebApi.DTOs;
using CinemaWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaWebApi.Endpoints;

public static class CinemaEndpoints
{
    public static RouteGroupBuilder MapCinemaEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (CinemaDbContext db, int page = 1, int pageSize = 10) =>
        {
            var query = db.Cinemas.AsNoTracking();

            var total = await query.CountAsync();
            var cinema = await query
                .OrderBy(c => c.Nome)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CinemaDTO
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Indirizzo = c.Indirizzo,
                    Citta = c.Citta
                })
                .ToListAsync();

            return Results.Ok(new { total, page, pageSize, data = cinema });
        });

        group.MapGet("/{id:int}", async (CinemaDbContext db, int id) =>
        {
            var c = await db.Cinemas.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (c is null) return Results.NotFound();

            return Results.Ok(new CinemaDTO
            {
                Id = c.Id,
                Nome = c.Nome,
                Indirizzo = c.Indirizzo,
                Citta = c.Citta
            });
        });

        group.MapPost("/", async (CinemaDbContext db, CinemaDTO dto) =>
        {
            var cinema = new Cinema
            {
                Nome = dto.Nome,
                Indirizzo = dto.Indirizzo,
                Citta = dto.Citta
            };

            db.Cinemas.Add(cinema);
            await db.SaveChangesAsync();

            return Results.Created($"/cinema/{cinema.Id}", new CinemaDTO
            {
                Id = cinema.Id,
                Nome = cinema.Nome,
                Indirizzo = cinema.Indirizzo,
                Citta = cinema.Citta
            });
        });

        group.MapPut("/{id:int}", async (CinemaDbContext db, int id, CinemaDTO dto) =>
        {
            var cinema = await db.Cinemas.FindAsync(id);
            if (cinema is null) return Results.NotFound();

            cinema.Nome = dto.Nome;
            cinema.Indirizzo = dto.Indirizzo;
            cinema.Citta = dto.Citta;

            await db.SaveChangesAsync();

            return Results.Ok(new CinemaDTO
            {
                Id = cinema.Id,
                Nome = cinema.Nome,
                Indirizzo = cinema.Indirizzo,
                Citta = cinema.Citta
            });
        });

        group.MapDelete("/{id:int}", async (CinemaDbContext db, int id) =>
        {
            var cinema = await db.Cinemas.FindAsync(id);
            if (cinema is null) return Results.NotFound();

            db.Cinemas.Remove(cinema);
            await db.SaveChangesAsync();

            return Results.NoContent();
        });

        return group;
    }
}
