# AGENTS.md

## Cursor Cloud specific instructions

### Project Overview

This is a **Student Management Web API** built with ASP.NET Core 8.0 and Entity Framework Core, using SQL Server as the database. It exposes CRUD endpoints at `/api/student`.

### Prerequisites

- .NET 8 SDK (installed at `$HOME/.dotnet`)
- Docker (for running SQL Server)
- EF Core CLI tools (`dotnet-ef`)

### Environment Setup

The .NET SDK is installed at `$HOME/.dotnet`. Ensure `PATH` includes:

```
export DOTNET_ROOT=$HOME/.dotnet
export PATH=$DOTNET_ROOT:$DOTNET_ROOT/tools:$PATH
```

### Running SQL Server

SQL Server runs via Docker container:

```bash
sudo dockerd &>/tmp/dockerd.log &
sleep 3
sudo docker start sqlserver 2>/dev/null || \
  sudo docker run -e 'ACCEPT_EULA=Y' -e 'SA_PASSWORD=YourStrong!Passw0rd' \
    -p 1433:1433 -d --name sqlserver mcr.microsoft.com/mssql/server:2022-latest
```

Wait ~5 seconds for SQL Server to become ready after starting.

### Running the API (Development Mode)

```bash
cd /workspace/StudentManagementAPI
ASPNETCORE_ENVIRONMENT=Development dotnet run --launch-profile http
```

The API will be available at `http://localhost:5158`. Swagger UI at `http://localhost:5158/swagger`.

### Running Migrations

```bash
cd /workspace/StudentManagementAPI
dotnet ef database update
```

### Key Gotchas

- The Docker daemon needs `sudo` and uses `fuse-overlayfs` storage driver (configured in `/etc/docker/daemon.json`).
- `iptables-legacy` must be set as the alternative (`update-alternatives --set iptables /usr/sbin/iptables-legacy`) for Docker networking to work in this cloud VM.
- The connection string in `appsettings.json` uses `localhost:1433` with `sa`/`YourStrong!Passw0rd`.
- The code lives on branch `cursor/student-management-api-5c7e`, not `main`.
- No automated test suite exists in the project currently; manual testing via curl or Swagger UI is the primary method.

### Build & Lint

```bash
cd /workspace/StudentManagementAPI
dotnet build              # Build
dotnet build /warnaserror # Lint-like check (treat warnings as errors)
```
