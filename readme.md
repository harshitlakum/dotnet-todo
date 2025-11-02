
# DotnetTodo — Minimal .NET 9 Todo API (SQLite, Swagger, Tests, Docker)

[![CI](https://github.com/<your-username>/dotnet-todo/actions/workflows/ci.yml/badge.svg)](../../actions)
![.NET](https://img.shields.io/badge/.NET-9.0-512BD4)
![License](https://img.shields.io/badge/License-MIT-lightgrey)

A clean, free-to-run C#/.NET 9 Web API showcasing SQLite + EF Core, minimal APIs with Swagger, xUnit tests, GitHub Actions CI, and a Docker image. Built small, educational, and portfolio-ready.

---

## Features
- **Minimal API + Swagger** (`/swagger`) with a tiny health check (`/healthz`)
- **SQLite + EF Core** (code-first, `todo.db`) with migrations
- **CRUD** for `/api/todos` (Id, Title, Done, CreatedUtc)
- **xUnit tests** (EF InMemory) and **GitHub Actions CI**
- **Docker** image for local/containerized runs

## Stack
- .NET 9, C# 12, Minimal APIs  
- EF Core (SQLite) · Swashbuckle (Swagger) · xUnit  
- GitHub Actions · Docker

## Project Structure
```

dotnet-todo/
├─ DotnetTodo.sln
├─ TodoApi/
│  ├─ Program.cs
│  ├─ appsettings.json
│  ├─ Models/Todo.cs
│  ├─ Data/TodoDb.cs
│  ├─ Migrations/...
│  └─ Dockerfile
├─ TodoApi.Tests/
│  └─ TodoTests.cs
└─ .github/workflows/ci.yml

````

---

## Quickstart (Local Dev)

> Requires .NET 9 SDK. For HTTPS prompts on macOS: `dotnet dev-certs https --trust`.

```bash
# from repo root
cd TodoApi
dotnet ef database update   # applies migrations, creates todo.db
dotnet run                  # starts on http://localhost:5178
````

Open **[http://localhost:5178/swagger](http://localhost:5178/swagger)**.

### cURL Smoke Test

```bash
# Create
curl -s -X POST http://localhost:5178/api/todos \
  -H "Content-Type: application/json" -d '{"title":"first task"}'

# List
curl -s http://localhost:5178/api/todos

# Update
curl -s -X PUT http://localhost:5178/api/todos/1 \
  -H "Content-Type: application/json" -d '{"title":"first task (edited)","done":true}'

# Get by id
curl -s http://localhost:5178/api/todos/1

# Delete
curl -s -X DELETE http://localhost:5178/api/todos/1
```

---

## API (Minimal)

* `GET /healthz` → `{ ok: true }`
* `GET /api/todos` → list todos
* `GET /api/todos/{id}` → single todo or 404
* `POST /api/todos` → create (requires `title`)
* `PUT /api/todos/{id}` → update title/done
* `DELETE /api/todos/{id}` → remove

---

## Testing

```bash
dotnet test
```

---

## Docker

```bash
cd TodoApi
docker build -t dotnet-todo:local .
docker run --rm -p 8080:8080 dotnet-todo:local

# verify
curl -s http://localhost:8080/healthz
```

---

## CI (GitHub Actions)

* Workflow: `.github/workflows/ci.yml`
* Runs restore, build, and test on every push/PR.

---

## Troubleshooting

* **Swagger 404 or curl empty:** ensure the app is running; the port in logs must match your curl/browser URL.
* **HTTPS redirect warning:** for local simplicity, HTTPS redirection is disabled in `Program.cs`.
* **EF tools:** if missing, install once: `dotnet tool install --global dotnet-ef`.

---

## License

MIT — see `LICENSE`.


