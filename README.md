# Code Assessment

Product catalogue application with an Angular frontend, an ASP.NET Core API, and a PostgreSQL database. Docker Compose builds and starts all three services.

## Requirements

- Docker Desktop installed and running (including Docker Compose v2).
- Ports `8080`, `5144`, and `5432` available.
- Internet access on the first run to download base images and dependencies.

## Run the application

From the repository root, where this README is located, run:

```bash
docker compose up --build -d
```

The first build and startup may take a few minutes. Compose waits for PostgreSQL to become healthy before starting the API. The API applies database migrations on startup.

Then open:

- **Web application:** [http://localhost:8080](http://localhost:8080)
- **API:** [http://localhost:5144/products](http://localhost:5144/products)
- **API through the website:** [http://localhost:8080/api/products](http://localhost:8080/api/products)
- **PostgreSQL:** `localhost:5432` (available to local tools only)
