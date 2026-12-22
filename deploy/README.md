# Lernzeit Backend: Deployment

This folder contains everything needed to run the backend, the database and phpMyAdmin with Docker, either locally or on a server.

| Folder | Contents |
|---|---|
| `deploy/db/` | MariaDB 12.3 |
| `deploy/backend/` | ASP.NET Core backend |
| `deploy/pma/` | phpMyAdmin (optional) |
| `deploy/nginx/` | Example vHosts for the server |

Requirement: Docker with Compose (Docker Desktop or Docker Engine).

Run all commands from the **root of the repository**. They work the same in PowerShell and Bash unless stated otherwise.

## 1. Create the Docker networks (once)

```
docker network create lernzeit
docker network create lernzeit-db
```

- `lernzeit`: frontend and backend
- `lernzeit-db`: backend, database and phpMyAdmin only

If Docker reports `already exists`, the network is already there. That is not an error.

## 2. Create the `.env` files

Copy each `.env.example` to `.env` and fill it in.

PowerShell:

```
Copy-Item deploy/db/.env.example deploy/db/.env
Copy-Item deploy/backend/.env.example deploy/backend/.env
Copy-Item deploy/pma/.env.example deploy/pma/.env
```

Bash:

```
cp deploy/db/.env.example deploy/db/.env
cp deploy/backend/.env.example deploy/backend/.env
cp deploy/pma/.env.example deploy/pma/.env
```

Generate passwords:

- Bash or Git Bash: `openssl rand -hex 32`
- PowerShell 7: `[Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).ToLower()`

What goes where:

| File | Value |
|---|---|
| `deploy/db/.env` | `DB_BIND_IP`: keep `127.0.0.1`. Only change it on a server if the database must be reachable through a VPN, then use the server's VPN IP. Never `0.0.0.0` or a public IP. |
| `deploy/db/.env` | `MARIADB_ROOT_PASSWORD` and `MARIADB_PASSWORD`: two different passwords |
| `deploy/backend/.env` | `AzureAd__TenantId`, `AzureAd__ClientId`, `AzureAd__Audience` from the app registration in Entra |
| `deploy/backend/.env` | `Server=` and `Port=` in `ConnectionStrings__Default`: `lernzeit-db` and `3306` if the database runs from `deploy/db` on the same host, otherwise host and port of the database |
| `deploy/backend/.env` | `Password=` in `ConnectionStrings__Default`: the same as `MARIADB_PASSWORD` |
| `deploy/pma/.env` | `PMA_ABSOLUTE_URI`: leave empty. phpMyAdmin detects its address by itself, also behind a reverse proxy with HTTPS. Only needed in special cases, e.g. when phpMyAdmin runs under a subpath. |
| `deploy/pma/.env` | `PMA_HOST` and `PMA_PORT`: `lernzeit-db` and `3306` if the database runs from `deploy/db` on the same host, otherwise host and port of the database |
| `deploy/backend/.env` | `Swagger__Enabled`: `true` shows Swagger UI at `/swagger` while we develop. Set it to `false` once the app goes live. |

Never commit `.env` files.

## 3. Start the database

```
docker compose -f deploy/db/docker-compose.yml up -d
docker compose -f deploy/db/docker-compose.yml ps
```

After about 30 seconds `lernzeit-db` must show `(healthy)`.

Skip this step if the database runs elsewhere. The networks from step 1 are still needed, because the Compose files use them.

## 4. Build and start the backend image

The image is not pulled from a registry, it is built locally. If the `Dockerfile` is not in the repository root, replace `.` with the path to it.

```
docker build -t lernzeit-backend:latest .
docker compose -f deploy/backend/docker-compose.yml up -d
```

The backend then runs on `http://127.0.0.1:8080`.

## 5. phpMyAdmin (optional)

```
docker compose -f deploy/pma/docker-compose.yml up -d
```

Available at `http://localhost:8082`. Leave the server field empty (it comes from `PMA_HOST`) and log in as `lernzeit` or `root` with the password from `deploy/db/.env`.

## Stopping

```
docker compose -f deploy/pma/docker-compose.yml down
docker compose -f deploy/backend/docker-compose.yml down
docker compose -f deploy/db/docker-compose.yml down
```

The database data is kept in the volume `lernzeit-db_data`.

## Additionally on a server

- The Compose folders live in `/opt/lernzeit/db`, `/opt/lernzeit/backend` and `/opt/lernzeit/pma`, the `.env` files with `chmod 600`.
- Automatic deployment needs a GitHub self-hosted runner with the label `lernzeit` on the server.
- nginx: copy `deploy/nginx/backend.conf` and `deploy/nginx/pma.conf` to `/etc/nginx/sites-available/`, change `server_name` to the real domain and enable them (example for the backend):

```
sudo ln -s /etc/nginx/sites-available/backend.conf /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl reload nginx
sudo certbot --nginx -d <domain>
```

`certbot` obtains the Let's Encrypt certificate and adds HTTPS to the vHost by itself.
