# WorkPlan 3 - Cinema Application (Mega Plan)

> Combinazione di PianoLavoro.md e Piano_di_Lavoro_App_Cinema.md
> Backend: ASP.NET Core .NET 9 + MariaDB | Frontend: Google Stitch (AI) | MCP Server

---

## FASE 1: Backend API (.NET 9 + MariaDB + NSwag)

| Step | Funzione | Stato |
|------|----------|-------|
| 1.1 | Setup progetto ASP.NET Core Minimal API `CinemaWebApi` | ⏳ |
| 1.2 | Installazione pacchetti NuGet (EF Core, Pomelo, NSwag, DotNetEnv) | ⏳ |
| 1.3 | Modello dati: Regista (Id, Nome, Cognome, Nazionalita) | ⏳ |
| 1.4 | Modello dati: Film (Id, Titolo, DataProduzione, RegistaId, Durata, CopertinaPath?, FilmatoPath?) | ⏳ |
| 1.5 | Modello dati: Cinema (Id, Nome, Indirizzo, Citta) | ⏳ |
| 1.6 | Modello dati: Proiezione (Id, CinemaId, FilmId, Data, Ora) + UNIQUE(CinemaId, FilmId, Data, Ora) | ⏳ |
| 1.7 | Relazioni: Regista 1-N Film, Film 1-N Proiezione, Cinema 1-N Proiezione | ⏳ |
| 1.8 | CinemaDbContext con Fluent API (PK, FK, unique index, campi opzionali) | ⏳ |
| 1.9 | Configurazione .env + MariaDB con Pomelo (`UseMySql`) | ⏳ |
| 1.10 | Mapping `DateOnly` / `TimeOnly` per Proiezione | ⏳ |
| 1.11 | NSwag OpenAPI (`AddOpenApiDocument`, `UseSwaggerUi` su `/swagger`) | ⏳ |
| 1.12 | DTO: RegistaDTO, FilmDTO, CinemaDTO, ProiezioneDTO, DatiProiezioneDTO | ⏳ |
| 1.13 | Endpoints `/registi` — GET (paginato), GET/{id}, POST, PUT/{id}, DELETE/{id} | ⏳ |
| 1.14 | Endpoints `/film` — GET (paginato), GET/{id}, POST, PUT/{id}, DELETE/{id} | ⏳ |
| 1.15 | Endpoints `/cinema` — GET (paginato), GET/{id}, POST, PUT/{id}, DELETE/{id} | ⏳ |
| 1.16 | Endpoints `/proiezioni` — GET (paginato), GET/{id}, POST, PUT/{id}, DELETE/{id} | ⏳ |
| 1.17 | Validazioni: esistenza FK, vincolo unique proiezione (409), HTTP codes coerenti | ⏳ |
| 1.18 | Fallback `DEFAULT_COVER_IMAGE_PATH` se CopertinaPath nullo | ⏳ |
| 1.19 | Migration iniziale + `dotnet ef database update` | ⏳ |
| 1.20 | Seeding dati: 3 registi, 4 film, 3 cinema, 5 proiezioni | ⏳ |
| 1.21 | Test CRUD completo via Swagger | ⏳ |

---

## FASE 2: MCP Server

| Step | Funzione | Stato |
|------|----------|-------|
| 2.1 | Setup MCP server per comunicazione con chat/agente AI | ⏳ |
| 2.2 | Strumenti MCP per operazioni CRUD sulle entita | ⏳ |
| 2.3 | Integrazione con frontend Google Stitch | ⏳ |

---

## FASE 3: Frontend UI (Google Stitch + AI)

| Step | Funzione | Stato |
|------|----------|-------|
| 3.1 | Homepage: film in programmazione, prossimamente, in evidenza | ⏳ |
| 3.2 | Layout responsivo ispirato a The Space Cinema | ⏳ |
| 3.3 | Dettagli film: trama, cast, genere, durata, trailer, locandina | ⏳ |
| 3.4 | Programmazione: filtri per cinema/data/ora/film | ⏳ |
| 3.5 | Selezione interattiva posti in sala (disponibili/occupati) | ⏳ |
| 3.6 | Carrello biglietti + riepilogo ordine | ⏳ |
| 3.7 | Pagine dettaglio cinema: indirizzo, mappa, contatti, servizi | ⏳ |
| 3.8 | Barra di ricerca film/cinema/generi con suggerimenti | ⏳ |

---

## FASE 4: Extra (Opzionali — da valutare)

| Step | Funzione | Stato |
|------|----------|-------|
| 4.1 | Sistema recensioni e valutazioni film | ⬜ |
| 4.2 | Wishlist film preferiti | ⬜ |
| 4.3 | Gift card / buoni regalo | ⬜ |
| 4.4 | Codici sconto | ⬜ |
| 4.5 | Dark mode | ⬜ |
| 4.6 | PWA (Progressive Web App) | ⬜ |

---

## Tecnologie

| Layer | Tecnologia |
|-------|------------|
| Backend | ASP.NET Core .NET 9 Minimal API |
| ORM | Entity Framework Core 9 + Pomelo MySQL |
| Database | MariaDB |
| API Docs | NSwag (Swagger UI) |
| Frontend | Google Stitch (AI-generated UI) |
| Comunicazione | MCP Server |
| Secrets | .env (DotNetEnv) |
| Versioning | Git + GitHub |

---

## Regole

1. Implementare uno step alla volta, verificando con `dotnet build` prima di proseguire
2. Ogni step completato va tracciato in `WorkLog.md`
3. Lavorare su branch `feature/iterazione-1-cinemawebapi`, non su `main`
4. Commit atomici per ogni step/fix
5. Push periodico sul branch remoto
6. PR finale verso `main` solo dopo approvazione
