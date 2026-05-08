using CinemaWebApi.Data;
using CinemaWebApi.DTOs;
using CinemaWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaWebApi.Endpoints;

public static class RegistiEndpoints
{
    public static RouteGroupBuilder MapRegistiEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (CinemaDbContext db, int page = 1, int pageSize = 10) =>
        {
            var query = db.Registi.AsNoTracking();

            var total = await query.CountAsync();
            var registi = await query
                .OrderBy(r => r.Cognome)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new RegistaDTO
                {
                    Id = r.Id,
                    Nome = r.Nome,
                    Cognome = r.Cognome,
                    Nazionalita = r.Nazionalita
                })
                .ToListAsync();

            return Results.Ok(new { total, page, pageSize, data = registi });
        });

        group.MapGet("/{id:int}", async (CinemaDbContext db, int id) =>
        {
            var r = await db.Registi.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
            if (r is null) return Results.NotFound();

            return Results.Ok(new RegistaDTO
            {
                Id = r.Id,
                Nome = r.Nome,
                Cognome = r.Cognome,
                Nazionalita = r.Nazionalita
            });
        });

        group.MapPost("/", async (CinemaDbContext db, RegistaDTO dto) =>
        {
            var regista = new Regista
            {
                Nome = dto.Nome,
                Cognome = dto.Cognome,
                Nazionalita = dto.Nazionalita
            };

            db.Registi.Add(regista);
            await db.SaveChangesAsync();

            return Results.Created($"/registi/{regista.Id}", new RegistaDTO
            {
                Id = regista.Id,
                Nome = regista.Nome,
                Cognome = regista.Cognome,
                Nazionalita = regista.Nazionalita
            });
        });

        group.MapPut("/{id:int}", async (CinemaDbContext db, int id, RegistaDTO dto) =>
        {
            var regista = await db.Registi.FindAsync(id);
            if (regista is null) return Results.NotFound();

            regista.Nome = dto.Nome;
            regista.Cognome = dto.Cognome;
            regista.Nazionalita = dto.Nazionalita;

            await db.SaveChangesAsync();

            return Results.Ok(new RegistaDTO
            {
                Id = regista.Id,
                Nome = regista.Nome,
                Cognome = regista.Cognome,
                Nazionalita = regista.Nazionalita
            });
        });

        group.MapDelete("/{id:int}", async (CinemaDbContext db, int id) =>
        {
            var regista = await db.Registi.FindAsync(id);
            if (regista is null) return Results.NotFound();

            db.Registi.Remove(regista);
            await db.SaveChangesAsync();

            return Results.NoContent();
        });

        return group;
    }
}
