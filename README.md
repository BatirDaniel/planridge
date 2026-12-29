# Planridge

Project management for small teams: tasks, boards, timelines, a shared calendar, time tracking and a wiki in one place.

![Overview page](docs/screenshots/overview.png)

## Features

- **Overview**: your open, overdue and upcoming tasks across all projects.
- **Tasks**: list, Kanban board with drag and drop, Gantt and calendar views, subtasks, filters, comments with mentions, Excel export.
- **Calendar**: events with attendees and responses, and unscheduled tasks you can drag onto a day.
- **Wiki**: folders and pages with autosave, version history and restore.
- **Time tracking**: hours per task, with totals by member and period.
- **Search**: `Ctrl K` or `⌘ K` finds tasks, wiki pages and projects.
- **Access control**: four project roles, three workspace roles and an editable permission matrix.
- **Live updates**: comments and notifications arrive without a refresh.
- **Interface**: light and dark themes, works on phones, available in English, Italian, Romanian and Russian.

## Screenshots

![Sign-in page](docs/screenshots/login.png)

| Board | Task details |
| --- | --- |
| ![Kanban board](docs/screenshots/board.png) | ![Task details](docs/screenshots/task.png) |

| Timeline | Calendar |
| --- | --- |
| ![Gantt timeline](docs/screenshots/gantt.png) | ![Calendar](docs/screenshots/calendar.png) |

| Wiki | Time tracking |
| --- | --- |
| ![Wiki page](docs/screenshots/wiki.png) | ![Time tracking](docs/screenshots/time.png) |

| Search | Dark theme |
| --- | --- |
| ![Search](docs/screenshots/search.png) | ![Overview in the dark theme](docs/screenshots/overview-dark.png) |

<p>
  <img src="docs/screenshots/mobile-overview.png" width="260" alt="Overview on a phone">
  <img src="docs/screenshots/mobile-board.png" width="260" alt="Board on a phone">
</p>

## Quick start

You need the [.NET SDK 10](https://dotnet.microsoft.com/download) and Node.js 22.12 or newer. No database server is needed: development uses a local SQLite file.

Start the API:

```bash
cd server/Planridge.Api
dotnet run
```

In a second terminal, start the client:

```bash
cd client
npm ci
npm run dev
```

Open <http://localhost:5173> and create an account. **The first account becomes the workspace administrator.**

To start with sample projects instead, choose a password (at least 8 characters, with a lowercase letter) and pass it on the first run, while the database is still empty:

```bash
Demo__Password='choose-a-password' dotnet run
```

Then sign in as `ana@planridge.example` with that password. The other demo accounts are `luca`, `mia` and `omar` at the same domain.

## Tests

```bash
cd server && dotnet test
cd client && npm run lint && npm run build
```

GitHub Actions runs the same checks on every pull request.

## Technology

| Part | Built with |
| --- | --- |
| Client | React 19, TypeScript, Vite, Tailwind CSS 4, shadcn/ui, TanStack Query and Table, Tiptap |
| Server | ASP.NET Core 10, Entity Framework Core, ASP.NET Core Identity, SignalR |
| Database | SQL Server in production, SQLite for development and tests |

## Documentation

- [Architecture](docs/architecture.md): how the code is organised and how requests flow
- [Configuration and deployment](docs/deployment.md): settings, secrets and going live
- [Access control](docs/access-control.md): roles and permissions
- [API reference](docs/api.md): endpoints
