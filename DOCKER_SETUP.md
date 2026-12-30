# Docker Compose Setup with Caddy

This setup uses Docker Compose with Caddy as a reverse proxy to handle HTTPS certificate management automatically.

## Files Created

- **docker-compose.yml** - Defines the services (Caddy, StravaDotNet app, and PostgreSQL)
- **Caddyfile** - Caddy configuration for reverse proxy and certificate handling
- **.env.example** - Template for environment variables

## How to Use

### 1. Build and Run

```bash
docker-compose up --build
```

Before starting, copy `.env.example` to `.env` and set a non-default `POSTGRES_PASSWORD`, your Auth0 settings, and your Strava API application's client ID and client secret (`STRAVA_CLIENT_ID` and `STRAVA_CLIENT_SECRET`). Compose passes these settings to the app; .NET User Secrets are not loaded in the container. Register `https://localhost:7444/api/Strava/StravaCallback` as the Strava application's authorization callback domain/URL. The app uses HTTP behind Caddy, so no app-container TLS certificate or `CERT_PASSWORD` is needed.

This will:
- Start PostgreSQL and persist its data in the `postgres-data` volume
- Build and start the StravaDotNet app after PostgreSQL is healthy
- Apply pending Entity Framework migrations when the app starts
- Start Caddy on port 7444 (HTTPS); Caddy automatically creates a self-signed certificate for development

The app connects to PostgreSQL using the Docker Compose service name. The example database name and user are intended for local development; choose a strong password and do not expose PostgreSQL's port publicly.

### Debug from Visual Studio

Open `StravaDotNet.sln`, select the **docker-compose** startup target, and press F5. Visual Studio starts `strava-app` with the debugger attached and starts `postgres` and `caddy` without debuggers; the database health check gates app startup. The Compose app runs in the Development environment so framework static web assets (including MudBlazor) are served from the debug output. The browser opens `http://localhost:7080` directly, so local Caddy certificate trust is not required for debugging. Caddy is also available at `https://localhost:7444` after the app starts, but its development certificate may need to be trusted by your browser. PostgreSQL data remains in the `postgres-data` volume.

The Compose profile still requires the root `.env` file and its configured Strava/Auth0 settings. To debug only the app against the Compose database, use this Compose target rather than the app's standalone **Container (Dockerfile)** profile; `Host=postgres` is resolvable only on the Compose network.

### 2. Access Your App

- **Frontend**: https://localhost:7444 (through Caddy)
- **Backend (from the app container)**: http://strava-app:8080
- **Backend (directly from the host)**: http://localhost:7080

The app's server-side `HttpClient` instances use `http://strava-app:8080` to call the API over the Compose network. The Strava OAuth callback uses the public `https://localhost:7444` address through Caddy; port 7444 belongs to Caddy, not the app container.

### 3. Certificate Management

Caddy automatically:
- Generates self-signed certificates for development
- Stores them in `caddy-data` volume
- Renews them as needed

For production with real domains, update the Caddyfile with:
```
https://yourdomain.com {
	reverse_proxy strava-app:8080
	tls your-email@example.com
}
```

## Network Communication

- The StravaDotNet app connects to PostgreSQL at `postgres:5432` on the Docker network
- The app's server-side API clients call `http://strava-app:8080` on the Docker network
- Compose maps the Strava OAuth client ID and secret from `.env` into `StravaUser:ClientId` and `StravaUser:Secret`; keep the actual `.env` private
- Caddy forwards browser-facing HTTPS requests to the app on `strava-app:8080`; OAuth redirects return through `https://localhost:7444`
- From your host machine, the frontend is available through `https://localhost:7444`; the app is also published directly at `http://localhost:7080`
- PostgreSQL is not published to the host; its data persists in the `postgres-data` volume

## Troubleshooting

If you get certificate errors:
1. Clear the Caddy volume: `docker volume rm strava_caddy-data strava_caddy-config`
2. Rebuild: `docker-compose up --build`

If Strava connection fails:
1. Confirm `.env` contains non-empty `STRAVA_CLIENT_ID` and `STRAVA_CLIENT_SECRET` values; Compose stops with an error if either is missing
2. Confirm `https://localhost:7444/api/Strava/StravaCallback` is registered for the Strava API application
3. Recreate the app after changing `.env`: `docker compose up --build -d`
4. Check app logs: `docker logs strava-app`

If the app can't reach its internal API, confirm `AppSettings__BaseAddress` is `http://strava-app:8080` and check the Compose network: `docker network ls` and `docker network inspect strava_strava-network`.

## Stopping

```bash
docker-compose down
```

To also remove volumes (including all PostgreSQL data):
```bash
docker-compose down -v
```
