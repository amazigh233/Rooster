# Sultana Staff Planner

Zelfstandige personeelsapplicatie voor Sultana BBQ met eigen frontend, backend, PostgreSQL database en JWT-login.

## 1. Projectstructuur

```text
src/
  SultanaStaffPlanner.Domain/          # Entities, enums, core model
  SultanaStaffPlanner.Application/     # DTO's en service interfaces
  SultanaStaffPlanner.Infrastructure/  # EF Core, services, seed data, migrations
  SultanaStaffPlanner.Api/             # .NET 9 Web API, JWT, controllers
  SultanaStaffPlanner.Web/             # React + TypeScript frontend
nginx/                                 # Reverse proxy config
scripts/                               # Backup script
docker-compose.yml                     # Productieachtige container setup
```

## 2. Database schema

Minimale tabellen zijn aanwezig: `Users`, `Employees`, `Schedules`, `ScheduleShifts`, `TimeClockEntries`, `TimeClockEvents` en `AuditLogs`.
Voor latere SaaS-uitbreiding is ook `Restaurants` toegevoegd en hebben kernentiteiten een `RestaurantId`.

## 3. Entity classes

Entities staan in `src/SultanaStaffPlanner.Domain/Entities`.
Enums staan in `src/SultanaStaffPlanner.Domain/Enums`.

## 4. EF Core DbContext

`StaffPlannerDbContext` staat in `src/SultanaStaffPlanner.Infrastructure/Persistence`.
De configuratie bevat indexes per restaurant, enum-string-conversies, relaties en auditvriendelijke timestamps.

## 5. Migrations

De eerste migration staat in:

```text
src/SultanaStaffPlanner.Infrastructure/Persistence/Migrations
```

Nieuwe migration maken:

```bash
dotnet ef migrations add NaamVanMigration \
  --project src/SultanaStaffPlanner.Infrastructure \
  --startup-project src/SultanaStaffPlanner.Api \
  --output-dir Persistence/Migrations
```

## 6. DTO's

DTO's staan per domein in `src/SultanaStaffPlanner.Application`, onder andere:

- `Auth`
- `Employees`
- `Schedules`
- `TimeClock`
- `Reports`
- `Audit`

## 7. Services

Interfaces staan in `Application/Abstractions`.
Implementaties staan in `Infrastructure/Services`.

Belangrijke businessregels voor inklokken zitten in `TimeClockService`.

## 8. Controllers

Controllers staan in `src/SultanaStaffPlanner.Api/Controllers`.
De gevraagde REST endpoints zijn aangemaakt voor auth, medewerkers, roosters, shifts, inklokken, rapportages en audit logging.

## 9. Auth/JWT setup

JWT staat in `Program.cs`.
Rollen: `Owner`, `Manager`, `Employee`.
Login heeft rate limiting via ASP.NET Core RateLimiter.
Wachtwoorden worden gehasht met BCrypt.

## 10. React frontend structuur

```text
src/SultanaStaffPlanner.Web/src/
  api/client.ts
  pages/
  shell/AppShell.tsx
  state/AuthContext.tsx
  styles.css
```

## 11. Belangrijkste React componenten

- `/login` loginpagina
- `/dashboard` aanwezig/pauze/laat/no-show overzicht
- `/employees` medewerkersbeheer
- `/schedules` weekrooster
- `/schedules/history` roosterhistorie
- `/time-clock` grote medewerkerkaarten voor inklokken
- `/reports` rapportages en CSV export
- `/settings` bedrijfsinstellingen

## 12. Docker setup

Services:

- `sultana-staff-api`
- `sultana-staff-web`
- `sultana-staff-db`
- `nginx`

Kopieer eerst `.env.example` naar `.env` en wijzig minimaal `POSTGRES_PASSWORD` en `JWT_SECRET`.

```bash
cp .env.example .env
docker compose up -d --build
```

Open daarna:

```text
http://localhost:8080
```

## 13. Seed data

Bij `Database__ApplyMigrationsOnStartup=true` voert de API migrations uit en seedt een eerste owner:

```text
E-mail: owner@sultanabbq.local
Wachtwoord: ChangeMe!12345
```

Wijzig dit wachtwoord direct na eerste login.

## 14. Lokaal starten

Backend:

```bash
dotnet restore
dotnet build SultanaStaffPlanner.sln
dotnet run --project src/SultanaStaffPlanner.Api
```

Frontend vereist een moderne Node versie, bij voorkeur Node 20 of 22:

```bash
cd src/SultanaStaffPlanner.Web
npm install
npm run dev
```

Voor lokaal gemak is Docker het meest consistent:

```bash
cp .env.example .env
docker compose up -d --build
```

## 15. Deploy op VPS

1. Installeer Docker en Docker Compose plugin.
2. Clone of upload deze map naar de VPS.
3. Maak `.env` op basis van `.env.example`.
4. Zet `PUBLIC_ORIGIN` op je domein, bijvoorbeeld `https://staff.sultanabbq.nl`.
5. Start met `docker compose up -d --build`.
6. Zet HTTPS voor de publieke Nginx laag via je VPS reverse proxy, Traefik, Caddy of Certbot.
7. Plan backups, bijvoorbeeld met cron:

```bash
0 3 * * * cd /pad/naar/app && ./scripts/backup-postgres.sh
```

## Security checklist

- JWT secret via environment variable.
- PostgreSQL wachtwoord via environment variable.
- BCrypt password hashing.
- Role based authorization op controllers.
- Login rate limiting.
- CORS beperkt via `PUBLIC_ORIGIN`.
- Geen wachtwoorden in audit logs.
- PostgreSQL backups via script.
