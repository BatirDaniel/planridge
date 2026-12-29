# Architecture

Planridge is a React single-page app that talks to an ASP.NET Core API over HTTPS and SignalR.

```mermaid
flowchart LR
  Browser[React client] -->|REST, JWT| Api[Planridge.Api]
  Browser <-->|SignalR| Api
  Api --> App[Planridge.Application]
  App --> Infra[Planridge.Infrastructure]
  Infra --> Db[(SQL Server or SQLite)]
```

## Server

| Project | Contains |
| --- | --- |
| `Planridge.Domain` | Enums and the `IProjectAccess` contract. No dependencies. |
| `Planridge.Infrastructure` | EF Core context, entities, migrations, Identity users, tokens, permissions, notifications and SignalR hubs |
| `Planridge.Application` | Use cases for projects, tasks, overview and search, and the DTOs |
| `Planridge.Api` | Controllers, authentication, rate limiting and startup |
| `Planridge.Tests` | Integration tests that run the real API against SQLite |

Projects, tasks, overview and search go through use-case classes in `Application`. Wiki, calendar, users and notifications still query the database from their controllers. When one of those needs new business rules, move the logic into a use case first.

`Application` depends on `Infrastructure` because use cases work with `AppDbContext` directly. This is a deliberate shortcut: there is no repository layer.

### Database

`DatabaseSetup` selects the provider from `Database:Provider`.

- **SQL Server** applies the migrations at startup.
- **SQLite** creates its schema from the current model and has no migrations. After changing an entity, delete `planridge.db`.

To add a migration, install the tool once with `dotnet tool install --global dotnet-ef`, then set the provider so that the migration is not generated for SQLite:

```bash
cd server
Database__Provider=SqlServer \
ConnectionStrings__DefaultConnection='Server=localhost;Database=PlanridgeDb;TrustServerCertificate=True' \
dotnet ef migrations add DescribeTheChange --project Planridge.Infrastructure --startup-project Planridge.Api
```

### Authentication

Signing in creates a `UserSession` row and returns a JWT that carries the session id. Every authenticated request checks that the session is still active, so signing out or revoking a session takes effect immediately.

### Live updates

| Hub | Event | Used for |
| --- | --- | --- |
| `/hubs/comments` | `ReceiveComment` | New comments on an open task. Only project members can join. |
| `/hubs/notifications` | `ReceiveNotification` | The notification bell |

## Client

| Folder in `client/src` | Contains |
| --- | --- |
| `api` | One module per API area, on a shared Axios instance |
| `pages` | One component per route |
| `components/ui` | shadcn/ui components |
| `components` | Feature components such as the board, calendar and wiki editor |
| `store` | Zustand stores for the signed-in user and theme |
| `i18n/locales` | Translations. All four files must have the same keys. |

Server data lives in TanStack Query. Task filters and the selected view live in the URL, so a view can be shared as a link.

Colors, radii and fonts are CSS variables in `client/src/index.css`, with a light and a dark value for each color.

Wiki pages are stored as HTML. Always display them through `WikiEditor`, which drops scripts and event handlers. Never insert that HTML into the page directly.
