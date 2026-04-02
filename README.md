# TaskFlow - Project Management System

A full-stack project management application inspired by tools like Jira and Trello, built with modern technologies and Clean Architecture.

## Tech Stack

| Layer | Technology |
|-------|-----------|
| **Backend** | ASP.NET Core 9, Entity Framework Core, SQL Server |
| **Frontend** | Angular 20, TypeScript, SCSS |
| **Real-time** | SignalR |
| **Auth** | JWT Authentication with Role-Based Access Control |

## Features

- **Kanban Board** — Drag-and-drop task management across columns (To Do, In Progress, Review, Done)
- **Project & Team Management** — Create projects, invite members, assign roles (Admin, Manager, Member)
- **Task Tracking** — Create, assign, prioritize, and track tasks with due dates and labels
- **Real-time Updates** — Live board sync using SignalR when team members move or update tasks
- **Dashboard & Analytics** — Visual charts showing project progress, team workload, and task distribution
- **Comments & Activity Log** — Collaborate on tasks with threaded comments and full activity history
- **JWT Authentication** — Secure login with role-based access control

## Architecture

```
TaskFlow/
├── TaskFlow.API/              # Web API layer - Controllers, Middleware
├── TaskFlow.Application/      # Business logic - Services, DTOs, Validators
├── TaskFlow.Core/             # Domain layer - Entities, Interfaces
├── TaskFlow.Infrastructure/   # Data access - EF Core, Repositories
└── TaskFlow.Frontend/         # Angular 20 SPA
```

## Getting Started

### Prerequisites
- .NET 9 SDK
- Node.js 20+
- SQL Server
- Angular CLI

### Run Backend
```bash
cd TaskFlow.API
dotnet restore
dotnet ef database update
dotnet run
```

### Run Frontend
```bash
cd TaskFlow.Frontend
npm install
ng serve
```

API will run on `https://localhost:7001` and frontend on `http://localhost:4200`

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register new user |
| POST | `/api/auth/login` | Login & get JWT token |
| GET | `/api/projects` | Get all projects |
| POST | `/api/projects` | Create new project |
| GET | `/api/projects/{id}/tasks` | Get project tasks |
| POST | `/api/tasks` | Create task |
| PUT | `/api/tasks/{id}/status` | Update task status (drag-drop) |
| GET | `/api/dashboard/stats` | Get dashboard analytics |

## Screenshots

> Coming soon

## License

This project is licensed under the MIT License.
