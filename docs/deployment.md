# Configuration and deployment

## API settings

Settings come from `appsettings.json`, then `appsettings.{Environment}.json`, user secrets (Development only) and environment variables. In an environment variable name, write `__` instead of `:`.

| Setting | Required | Description |
| --- | --- | --- |
| `Jwt:Key` | Yes, outside Development | Token signing key, at least 32 bytes. Secret. |
| `ConnectionStrings:DefaultConnection` | Yes | Database connection string. Secret if it has a password. |
| `Database:Provider` | No | `SqlServer` (default) or `Sqlite` (default in Development) |
| `Cors:AllowedOrigins` | Yes, if the client is on another origin | List of client origins, such as `Cors__AllowedOrigins__0` |
| `Jwt:Issuer`, `Jwt:Audience` | No | Defaults are `PlanridgeApi` and `PlanridgeClient` |
| `RateLimiting:AuthPerMinute` | No | Sign-in and sign-up attempts per minute. Default 10. |
| `Demo:Password` | No | Adds demo data to an empty database. Do not set it in production. |

The API refuses to start outside Development without a valid `Jwt:Key`. In Development it uses a temporary key, so a restart signs everyone out. To keep one key across restarts:

```bash
cd server/Planridge.Api
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)"
```

## Client settings

| Variable | Description |
| --- | --- |
| `VITE_API_ORIGIN` | Origin of the API, without a trailing slash. Defaults to `http://localhost:5102`. |

Copy `client/.env.example` to `client/.env.local` to change it. The value is built into the JavaScript that browsers download, so never put a secret in a `VITE_` variable.

## Keeping secrets out of git

`.gitignore` excludes `.env` files, `appsettings.Local.json`, `appsettings.Production.json`, private keys, local databases and uploaded files. Commit only `.env.example`. If a secret is ever committed, replace it: deleting it in a later commit does not remove it from history.

## Deploying

1. Create an empty SQL Server database, and a login that can change its schema.
2. Publish the API:

   ```bash
   cd server
   dotnet publish Planridge.Api -c Release -o publish
   ```

3. Set the environment variables on the server:

   ```bash
   ASPNETCORE_ENVIRONMENT=Production
   Jwt__Key=<output of: openssl rand -base64 48>
   ConnectionStrings__DefaultConnection=<your connection string>
   Cors__AllowedOrigins__0=https://app.example.com
   ```

4. Run `dotnet Planridge.Api.dll` behind a reverse proxy that handles HTTPS and forwards WebSocket connections for `/hubs`. Migrations run at startup.
5. Build the client and serve `client/dist` as static files. Send unknown paths to `index.html`.

   ```bash
   cd client
   npm ci
   VITE_API_ORIGIN=https://api.example.com npm run build
   ```

6. Check that `https://api.example.com/health` returns `Healthy`, then create your own account straight away, because the first account becomes the administrator.

## Before going live

- **Sign-up is open.** Anyone who can reach the app can create an account. Restrict access at the proxy if that is not what you want.
- **There is no password reset by email.** The app sends no email.
- **Uploaded images are public to anyone with the link.** They are stored in `wwwroot/uploads` under random names. Keep that folder on persistent storage and back it up with the database.
- **Run one API instance.** SignalR has no backplane, and the sign-in limit is counted per instance.
- **Check the sign-in limit behind a proxy.** The API does not read forwarded headers, so it may see every visitor as one address and apply the limit to all of them together. Image links are also built from the host and scheme the API sees, so make the proxy pass the original host.

## Moving an existing CedPlan database

The tables did not change, so an existing SQL Server database keeps working. Put its name in the connection string. Everyone has to sign in again, and new passwords need at least 8 characters. Back up the database first.
