# Virtual Theme Park

> **Note:** this is a copy of a team project built for the *Diseño de Aplicaciones 2* course at Universidad ORT Uruguay (2025). The original repository is private and belongs to the course organization. This copy has the final version of the code, without the commit history.

Web application to manage a virtual theme park. It covers attractions, tickets, visitor access control, special events, incidents and preventive maintenance, plus a points and rewards system with rankings.

## Tech stack

- **Backend:** C# with .NET 8, ASP.NET Core Web API, Entity Framework Core, SQL Server, JWT authentication
- **Frontend:** Angular 19, TypeScript
- **Testing:** MSTest, Moq
- **Infrastructure:** Docker, Docker Compose

## Highlights

- Layered backend (Domain, Services, DataAccess, Api, DTO, DependencyInjection), with unit tests for the main layers.
- Plugin system for scoring strategies. New strategies are compiled as separate DLLs and loaded at runtime from the `Plugins` folder. `ExternalStrategies` has an example.
- Database migrations run automatically when the API starts.

## Running it locally

You need Docker.

```bash
docker compose up --build
```

- Frontend: http://localhost:8081
- API: http://localhost:8080

The database starts empty. The `Datos/db` folder has SQL scripts with the schema and sample data. The passwords and keys in `docker-compose.yml` are local development defaults.

## Team

Built by a team of three students at Universidad ORT Uruguay, including Guillermo Golpe Pini.
