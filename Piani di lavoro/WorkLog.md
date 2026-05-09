# WorkLog — Cinema Application

> Tracciamento implementazioni, build e commit.
> Progetto: CinemaWebApi + Google Stitch UI + MCP Server
> Repo: https://github.com/scimoxx/Info_project_opencode.git
> Branch: `feature/iterazione-1-cinemawebapi`

---

## Legenda

| Simbolo | Significato |
|---------|-------------|
| ✅ | Completato |
| 🔧 | Fix / Modifica |
| ⏳ | In corso |
| ❌ | Fallito / Bloccato |
| 📝 | Documentazione |

---

## Cronologia

### [08/05/2026] — Commit: Inizializzazione
- ✅ Creato WorkPlan3_MegaPlan.md
- ✅ Creato WorkLog.md
- ✅ Inizializzato repo Git + remote GitHub
- ✅ Creato branch `feature/iterazione-1-cinemawebapi`

### [08/05/2026] — Commit: Backend FASE 1 completato
- ✅ 1.1 Setup progetto ASP.NET Core Minimal API `CinemaWebApi`
- ✅ 1.2 Installati pacchetti NuGet (EF Core 9.0.11, Pomelo.MySql 9.x, NSwag 14.7.1, DotNetEnv 3.2.0)
- ✅ 1.3-1.7 Modello dati: Regista, Film, Cinema, Proiezione con relazioni
- ✅ 1.8 CinemaDbContext con Fluent API (PK, FK, unique constraint)
- ✅ 1.9 Configurazione .env + MariaDB con Pomelo
- ✅ 1.10 Mapping DateOnly/TimeOnly per Proiezione
- ✅ 1.11 NSwag OpenAPI con Swagger UI su `/swagger`
- ✅ 1.12 DTOs: RegistaDTO, FilmDTO, CinemaDTO, ProiezioneDTO, DatiProiezioneDTO
- ✅ 1.13-1.16 Endpoints CRUD con MapGroup + paginazione (registi, film, cinema, proiezioni)
- ✅ 1.17 Validazioni FK e vincolo unique proiezione (409 Conflict)
- ✅ 1.18 Fallback DEFAULT_COVER_IMAGE_PATH se CopertinaPath nullo
- ✅ 1.19 Migration InitialCreate generata
- ✅ 1.20 DataSeeder: 3 registi, 4 film, 3 cinema, 5 proiezioni
- ✅ 1.21 Build: 0 errori

### [08/05/2026] — Commit: MariaDB + test API
- ✅ Installato MariaDB 12.2.2 (porta 3306)
- ✅ Database `cinema_db` creato (utf8mb4)
- ✅ Migration `InitialCreate` applicata — tabelle: Registi, Film, Cinemas, Proiezioni
- ✅ Seeding eseguito: 3 registi, 4 film, 3 cinema, 5 proiezioni
- ✅ App avviata su `http://localhost:5114`
- ✅ Test CRUD:
  - GET /registi → 3 elementi (ordinati per Cognome) ✅
  - GET /film → 4 elementi (ordinati per Titolo, con RegistaNome) ✅
  - GET /cinema → 3 elementi (ordinati per Nome) ✅
  - GET /proiezioni → 5+ elementi (ordinati per Data/Ora) ✅
  - POST /proiezioni → 201 Created ✅
  - DUPLICATE POST → 409 Conflict ✅
  - GET /registi/404 → 404 Not Found ✅
- ✅ Swagger UI funzionante su `/swagger`
- ✅ NSwag OpenAPI spec su `/swagger/v1/swagger.json`
- ✅ Default cover fallback: `DEFAULT_COVER_IMAGE_PATH` da .env

### Struttura progetto
```
app_cinema/backend/CinemaWebApi/
├── Models/          # Regista.cs, Film.cs, Cinema.cs, Proiezione.cs
├── Data/            # CinemaDbContext.cs, DataSeeder.cs
├── DTOs/            # RegistaDTO.cs, FilmDTO.cs, CinemaDTO.cs, ProiezioneDTO.cs, DatiProiezioneDTO.cs
├── Endpoints/       # RegistiEndpoints.cs, FilmEndpoints.cs, CinemaEndpoints.cs, ProiezioniEndpoints.cs
├── Migrations/      # InitialCreate
├── .env + .env.example
└── Program.cs       # Startup + NSwag + MariaDB config
```

---

