# Docker Compose Setup with Caddy

This setup uses Docker Compose with Caddy as a reverse proxy to handle HTTPS certificate management automatically.

## Files Created

- **docker-compose.yml** - Defines the services (Caddy + StravaDotNet app)
- **Caddyfile** - Caddy configuration for reverse proxy and certificate handling
- **.env.example** - Template for environment variables

## How to Use

### 1. Build and Run

```bash
docker-compose up --build
```

This will:
- Start Caddy on port 7444 (HTTPS)
- Build and start the StravaDotNet app
- Caddy automatically creates a self-signed certificate for development

### 2. Access Your App

- **Frontend**: https://localhost:7444
- **Backend (from container)**: https://caddy:443 (automatically configured in secrets.json)
- **Backend (from host)**: https://host.docker.internal:7444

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

- The StravaDotNet app is configured to reach Caddy via `https://caddy:443` (Docker network)
- Caddy forwards requests to the app on `strava-app:8080`
- From your host machine, everything goes through `https://localhost:7444`

## Troubleshooting

If you get certificate errors:
1. Clear the Caddy volume: `docker volume rm strava_caddy-data strava_caddy-config`
2. Rebuild: `docker-compose up --build`

If the app can't connect to Caddy:
1. Check container network: `docker network ls` and `docker network inspect strava_strava-network`
2. Check Caddy logs: `docker logs strava-caddy`
3. Check app logs: `docker logs strava-app`

## Stopping

```bash
docker-compose down
```

To also remove volumes:
```bash
docker-compose down -v
```
