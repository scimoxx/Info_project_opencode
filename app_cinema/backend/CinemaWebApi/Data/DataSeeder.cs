using CinemaWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaWebApi.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(CinemaDbContext db)
    {
        if (await db.Registi.AnyAsync()) return;

        var registi = new List<Regista>
        {
            new() { Nome = "Christopher", Cognome = "Nolan", Nazionalita = "Britannica" },
            new() { Nome = "Quentin", Cognome = "Tarantino", Nazionalita = "Statunitense" },
            new() { Nome = "Paolo", Cognome = "Sorrentino", Nazionalita = "Italiana" }
        };
        db.Registi.AddRange(registi);
        await db.SaveChangesAsync();

        var film = new List<Film>
        {
            new() { Titolo = "Inception", DataProduzione = new DateOnly(2010, 7, 16), RegistaId = registi[0].Id, Durata = 148, CopertinaPath = "/media/covers/inception.jpg" },
            new() { Titolo = "Pulp Fiction", DataProduzione = new DateOnly(1994, 10, 14), RegistaId = registi[1].Id, Durata = 154, CopertinaPath = "/media/covers/pulp-fiction.jpg" },
            new() { Titolo = "La Grande Bellezza", DataProduzione = new DateOnly(2013, 5, 21), RegistaId = registi[2].Id, Durata = 142, CopertinaPath = "/media/covers/grande-bellezza.jpg" },
            new() { Titolo = "Interstellar", DataProduzione = new DateOnly(2014, 11, 7), RegistaId = registi[0].Id, Durata = 169, CopertinaPath = "/media/covers/interstellar.jpg" }
        };
        db.Film.AddRange(film);
        await db.SaveChangesAsync();

        var cinema = new List<Cinema>
        {
            new() { Nome = "The Space Cinema Roma", Indirizzo = "Via delle Vigne Nuove, 1", Citta = "Roma" },
            new() { Nome = "The Space Cinema Milano", Indirizzo = "Viale Umbria, 60", Citta = "Milano" },
            new() { Nome = "The Space Cinema Napoli", Indirizzo = "Via Nuova Poggioreale, 160", Citta = "Napoli" }
        };
        db.Cinemas.AddRange(cinema);
        await db.SaveChangesAsync();

        var proiezioni = new List<Proiezione>
        {
            new() { CinemaId = cinema[0].Id, FilmId = film[0].Id, Data = new DateOnly(2026, 5, 10), Ora = new TimeOnly(18, 0) },
            new() { CinemaId = cinema[0].Id, FilmId = film[1].Id, Data = new DateOnly(2026, 5, 10), Ora = new TimeOnly(21, 0) },
            new() { CinemaId = cinema[1].Id, FilmId = film[2].Id, Data = new DateOnly(2026, 5, 11), Ora = new TimeOnly(17, 30) },
            new() { CinemaId = cinema[1].Id, FilmId = film[3].Id, Data = new DateOnly(2026, 5, 11), Ora = new TimeOnly(20, 0) },
            new() { CinemaId = cinema[2].Id, FilmId = film[0].Id, Data = new DateOnly(2026, 5, 12), Ora = new TimeOnly(19, 0) }
        };
        db.Proiezioni.AddRange(proiezioni);
        await db.SaveChangesAsync();
    }
}
