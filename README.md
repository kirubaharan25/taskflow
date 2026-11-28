# TaskFlow

A small task management web API.

## Tech Stack

- [.NET 10](https://dotnet.microsoft.com/)
- ASP.NET Core Minimal APIs
- xUnit

## Project Structure

```
taskflow/
├── taskflow.slnx                     # Solution file (XML-based .slnx format)
├── src/
│   ├── TaskFlow.Domain/              # Core entities, value objects, domain rules (no dependencies)
│   ├── TaskFlow.Application/         # Use cases, interfaces, DTOs (depends on Domain)
│   ├── TaskFlow.Infrastructure/      # Persistence and external services (depends on Application)
│   └── TaskFlow.Api/                 # HTTP endpoints and composition root (depends on Application + Infrastructure)
└── tests/
    └── TaskFlow.Tests/               # xUnit test project
```

### Dependency Flow

```
Api ──► Application ──► Domain
 │           ▲
 └──► Infrastructure
```