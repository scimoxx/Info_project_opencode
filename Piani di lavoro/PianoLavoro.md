# Piano di lavoro - CinemaWebApi

## 1) Setup progetto
- Creare un progetto ASP.NET Core Web API Minimal API chiamato `CinemaWebApi`.
- Verificare uso di `.NET 9`.
- Installare pacchetti NuGet richiesti (versioni esplicite):
  - `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` `9.0.11`
  - `Microsoft.AspNetCore.OpenApi` `9.0.11`
  - `Microsoft.EntityFrameworkCore.Design` `9.0.11`
  - `Pomelo.EntityFrameworkCore.MySql` `9.*` (compatibile con EF Core 9)
  - `DotNetEnv` (caricamento variabili da `.env`)
  - `NSwag.AspNetCore` (solo se si sceglie NSwag per OpenAPI)

## 2) Struttura cartelle
- `Models/` -> entita EF Core
- `Data/` -> `CinemaDbContext`
- `DTOs/` -> DTO input/output
- `Endpoints/` -> classi endpoint divise per entita

## 3) Modello dati
Entita da implementare:
- `Regista(Id, Nome, Cognome, Nazionalita)`
- `Film(Id, Titolo, DataProduzione, RegistaId, Durata, CopertinaPath?, FilmatoPath?)`
- `Cinema(Id, Nome, Indirizzo, Citta)`
- `Proiezione(Id, CinemaId, FilmId, Data, Ora)`

Relazioni:
- `Regista` 1-N `Film`
- `Film` 1-N `Proiezione`
- `Cinema` 1-N `Proiezione`

Vincoli:
- PK autoincrementale su `Proiezione.Id`
- Vincolo `UNIQUE` su `(CinemaId, FilmId, Data, Ora)`
- Definire lunghezze massime e campi obbligatori principali (es. nomi, titolo, indirizzo)

## 4) DbContext e configurazione EF Core
- Creare `CinemaDbContext` in `Data/` con costruttore:
  - `public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options) { }`
- Configurare con Fluent API:
  - chiavi primarie
  - foreign key
  - unique index per `Proiezione`
  - proprieta opzionali (`CopertinaPath`, `FilmatoPath`)
- Configurare MariaDB con Pomelo in `Program.cs` usando `UseMySql(...)`.
- Stabilire tipo data/ora per proiezioni:
  - preferito: `DateOnly` (`Data`) e `TimeOnly` (`Ora`) con mapping EF Core

## 5) Configurazione .env e secrets
- Creare file `.env.example` con variabili necessarie (senza valori sensibili reali).
- Creare file `.env` locale per sviluppo.
- Assicurare che `.env` sia ignorato da Git (`.gitignore`).
- Caricare automaticamente `.env` all'avvio applicazione (`DotNetEnv.Env.Load()`).
- Usare variabili ambiente per costruire la connessione DB:
  - host, port, db name, user, password.
- Definire in `.env` il path dell'immagine di copertina di default:
  - `DEFAULT_COVER_IMAGE_PATH=/media/defaults/cover-default.jpg`
- Mantenere fallback su `appsettings.json` se necessario.

## 6) Swagger / OpenAPI (scelta fissata)
Usare NSwag come standard del progetto.

### NSwag
- `AddEndpointsApiExplorer()`
- `AddOpenApiDocument(...)`
- In Development:
  - `UseOpenApi()`
  - `UseSwaggerUi(...)` su path `/swagger`

## 7) DTO
Creare DTO senza navigation properties:
- `RegistaDTO`
- `FilmDTO` (con `CopertinaPath?` e `FilmatoPath?`)
- `CinemaDTO`
- `ProiezioneDTO`
- `DatiProiezioneDTO` (input create/update proiezioni, se distinto)

## 8) Endpoints con MapGroup (CRUD completo)
Usare naming coerente e uniforme (preferenza: italiano completo).

- `RegistiEndpoints` -> `app.MapGroup("/registi")`
  - `GET /registi`
  - `GET /registi/{id}`
  - `POST /registi`
  - `PUT /registi/{id}`
  - `DELETE /registi/{id}`

- `FilmEndpoints` -> `app.MapGroup("/film")`
  - `GET /film`
  - `GET /film/{id}`
  - `POST /film` (gestisce `CopertinaPath?` e `FilmatoPath?`)
  - `PUT /film/{id}` (gestisce `CopertinaPath?` e `FilmatoPath?`)
  - `DELETE /film/{id}`

- `CinemaEndpoints` -> `app.MapGroup("/cinema")`
  - `GET /cinema`
  - `GET /cinema/{id}`
  - `POST /cinema`
  - `PUT /cinema/{id}`
  - `DELETE /cinema/{id}`

- `ProiezioniEndpoints` -> `app.MapGroup("/proiezioni")`
  - `GET /proiezioni`
  - `GET /proiezioni/{id}`
  - `POST /proiezioni`
  - `PUT /proiezioni/{id}`
  - `DELETE /proiezioni/{id}`

- Per le liste (`GET`), prevedere paginazione base (`page`, `pageSize`).

## 9) Validazioni
- Verificare esistenza FK su create/update (`RegistaId`, `FilmId`, `CinemaId`).
- Gestire violazione vincolo unique proiezione.
- Salvare nel DB solo i path dei file media (niente blob binari).
- Se `CopertinaPath` e' nullo/vuoto, impostare automaticamente il path di default (`DEFAULT_COVER_IMAGE_PATH`, con fallback sicuro lato applicazione).
- `FilmatoPath` opzionale.
- Restituire codici HTTP coerenti (`200`, `201`, `204`, `400`, `404`, `409`).

## 10) Migrations e database
- Creare migration iniziale:
  - `dotnet ef migrations add InitialCreate`
- Applicare migration:
  - `dotnet ef database update`
- Includere nella migration le colonne opzionali `CopertinaPath` e `FilmatoPath` per `Film`.
- Se necessario:
  - `dotnet tool install --global dotnet-ef --version 9.0.11`

## 11) Workflow Git (obbligatorio)
- Ogni implementazione va sviluppata su un branch feature dedicato.
- Per questa iterazione usare: `feature/iterazione-1-cinemawebapi`.
- Non si lavora direttamente su `main`.
- Flusso operativo per questa iterazione:
  - implementazione step-by-step sul branch feature
  - test/verifica al termine di ogni step
  - push periodico del branch remoto
  - apertura di una sola Pull Request finale verso `main`
- Il merge su `main` avviene solo dopo approvazione esplicita della PR finale.
- Dopo il merge:
  - aggiornare `docs/project/status.md` e `docs/project/changelog.md`
  - eliminare il branch feature (locale/remoto) se non piu necessario

## 12) Seeding dati iniziali
- Creare classe `DataSeeder` per popolare il database con dati di test.
- Dati da inserire:
  - 3 registi
  - 4 film (associati ai registi)
  - 3 cinema
  - 5 proiezioni (associate a cinema e film)
- Eseguire il seeding al primo avvio dell'applicazione (se DB vuoto).
- Verificare che i dati siano presenti via Swagger o query diretta.

## 13) Strategia implementazione e test (obbligatoria)
- Implementare uno step alla volta, nell'ordine definito dal piano.
- Non passare allo step successivo senza verifica dello step corrente.
- Verifica minima per ogni step:
- `dotnet restore` (quando richiesto da nuove dipendenze)
- `dotnet build`
- test manuali mirati su endpoint interessati (quando disponibili)
- Tracciare l'esito sintetico dei test di step in `docs/project/status.md`.

## 14) Verifica finale
- Avvio applicazione.
- Test completo CRUD via Swagger/OpenAPI per tutte le entita.
- Verifica vincolo unique su proiezioni e controlli FK.
- Verifica fallback `DEFAULT_COVER_IMAGE_PATH`.
- Verifica dati iniziali caricati correttamente.
- Aggiornare documentazione di iterazione:
- `docs/project/status.md`
- `docs/project/changelog.md`
