# ABC Pharmacy

Full-stack pharmacy management application with .NET 10 Web API, React 19 frontend, and SQL Server database.

- **Default data store:** JSON (file-based, no database required)
- **Optional:** SQL Server (used automatically in Docker)

---

## Architecture

| Service        | Technology           | Container Port | Host Port |
| -------------- | -------------------- | -------------- | --------- |
| **SQL Server** | Azure SQL Edge       | 1433           | 1434      |
| **API**        | .NET 10 Web API      | 8080           | 5251      |
| **Client**     | React 19 + Nginx     | 80             | 3000      |

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (for local development)
- [Node.js 18+](https://nodejs.org/) (for React client)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (only for Docker deployment)

---

## How to Run the Application

### Option 1 — Console Launcher (Recommended for Development)

The launcher provides an interactive menu to start the API, client, or both.

```bash
cd PharmacyLauncher
dotnet run
```

Menu options:
1. Start API only (http://localhost:5251)
2. Start React client only (http://localhost:3000)
3. Start both API + React
4. Build React & copy to API wwwroot, then start API (single-server mode)
5. Exit

### Option 2 — Run API and Client Separately

**Terminal 1 — Start the API:**

```bash
cd PharmacyApi
dotnet run
```

API runs at http://localhost:5251  
Swagger UI at http://localhost:5251/swagger

**Terminal 2 — Start the React client:**

```bash
cd pharmacy-client
npm install    # first time only
npm start
```

Client runs at http://localhost:3000

### Option 3 — API Only (Swagger / Postman Testing)

```bash
cd PharmacyApi
dotnet run
```

Open http://localhost:5251/swagger to test all endpoints.

### Option 4 — Single-Server Mode (API serves React build)

Build the React app and copy output into the API's `wwwroot` folder so the API serves everything on one port:

```bash
cd pharmacy-client
npm install
npm run build

# Copy build output to API wwwroot
cp -r build/ ../PharmacyApi/wwwroot/
```

Then start the API:

```bash
cd ../PharmacyApi
dotnet run
```

Everything runs at http://localhost:5251

### Data Store Configuration

By default the application uses **JSON file storage** (no database needed). To switch to SQL Server locally, edit `PharmacyApi/appsettings.json`:

```json
"DataStore": {
  "Type": "Sql"
}
```

When running via Docker, SQL Server is used automatically.

---

## Docker Deployment

### Quick Start

```bash
# Clone and navigate to the project
cd ABCPharmacy

# Build and start all containers
docker compose up -d --build
```

Once all three containers are running:

- **Frontend:** http://localhost:3000
- **API / Swagger:** http://localhost:5251/swagger

### Default Login Credentials

| Username | Password      | Role    |
| -------- | ------------- | ------- |
| admin1   | Password123   | Admin   |
| admin2   | Password123   | Admin   |
| manager1 | Password123   | Manager |
| staff1   | Password123   | Staff   |

---

## Docker Commands

### Build & Run

```bash
# Build images and start all services in background
docker compose up -d --build

# Start without rebuilding (if images already exist)
docker compose up -d
```

### Stop & Remove

```bash
# Stop all containers (preserves data volumes)
docker compose down

# Stop and remove data volumes (full reset)
docker compose down -v
```

### View Logs

```bash
# All services
docker compose logs -f

# Specific service
docker compose logs -f api
docker compose logs -f client
docker compose logs -f sqlserver
```

### Check Status

```bash
# Show running containers
docker compose ps

# Show container resource usage
docker compose top
```

### Rebuild a Single Service

```bash
# Rebuild and restart only the API
docker compose up -d --build api

# Rebuild and restart only the client
docker compose up -d --build client
```

### Restart Services

```bash
# Restart all services
docker compose restart

# Restart a single service
docker compose restart api
```

### Access Container Shell

```bash
# API container
docker exec -it pharmacy-api bash

# SQL Server container
docker exec -it pharmacy-sqlserver bash
```

---

## Environment Variables

Override defaults by setting environment variables or creating a `.env` file in the project root.

| Variable         | Default                                              | Description              |
| ---------------- | ---------------------------------------------------- | ------------------------ |
| `SA_PASSWORD`    | `Pharmacy@Strong123`                                 | SQL Server SA password   |
| `JWT_KEY`        | `ABCPharmacy_SuperSecret_Key_2025_MinLength32Chars`  | JWT signing key          |

Example `.env` file:

```env
SA_PASSWORD=MyCustomP@ssw0rd
JWT_KEY=my_custom_jwt_secret_key_32chars_min
```

---

## Port Conflicts

If port `1434` conflicts with an existing SQL Server, update the port mapping in `docker-compose.yml`:

```yaml
ports:
  - "1435:1433"   # Change 1434 to another free port
```

Similarly for API (`5251`) or client (`3000`).

---

## Troubleshooting

| Problem                          | Solution                                                          |
| -------------------------------- | ----------------------------------------------------------------- |
| SQL Server unhealthy             | Check logs: `docker compose logs sqlserver`                       |
| API won't start                  | Ensure SQL is healthy first: `docker compose ps`                  |
| Port already in use              | Change host port in `docker-compose.yml` or stop conflicting app  |
| Stale build / code not updating  | Rebuild: `docker compose up -d --build`                           |
| Full reset                       | `docker compose down -v` then `docker compose up -d --build`      |
