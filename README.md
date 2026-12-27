# C# Learning Academy

**Interactive Beginner-to-Professional C# & ASP.NET Core Learning Platform** — powered by **Angular 20 + Monaco Editor + ASP.NET Core 8 Web API + SQL Server 2022 + Isolated C# Code Runner**.

## Key Features Implemented

- **Complete Module 01: C# Introduction and Syntax** (All **15 lessons** fully seeded in SQL Server with beginner-friendly **Hinglish explanations**, English technical definitions, line-by-line breakdowns, 45 real-world examples, 15 ASP.NET Core examples, 15 practice exercises & 45 quiz questions with Hinglish explanations).
- **19-Module Curriculum Roadmap** catalog seeded in SQL Server.
- **Angular 20 Standalone UI** (Signals, `computed()`, Zoneless change detection, Bootstrap 5, Bootstrap Icons, Light default + Dark theme toggle).
- **W3Schools / Microsoft Learn-inspired 3-Column Tutorial Layout** (Collapsible searchable sidebar + full 19-section lesson view + Right Table of Contents & Quick Notes panel).
- **Monaco Editor Integration** (C# syntax highlighting, auto-indent, bracket colorization, Copy, Reset, `Ctrl+Enter` Run shortcut, theme sync).
- **Real Isolated C# Compilation & Execution** via separate `CSharpAcademy.Runner` service (never executes user code in the main API process!).
- **Hardened Docker Architecture** (`Dockerfile.api`, `Dockerfile.runner`, `Dockerfile.sandbox`, `Dockerfile.ui`, `docker-compose.yml` with internal-only no-egress network, non-root user, read-only rootfs, `cap_drop: ALL`, `no-new-privileges`, memory/CPU/PID limits).

## Project Structure

See [ARCHITECTURE.md](docs/ARCHITECTURE.md), [ROADMAP.md](docs/ROADMAP.md), and [SECURITY.md](docs/SECURITY.md).

## Local Development Quick Start (Without Docker)

> Note: Existing starter app in the parent workspace root is untouched. Run all commands from `CSharpLearningAcademy/`.

### 1. Start Isolated C# Runner (Port 5150)
```powershell
dotnet run --project backend/CSharpAcademy.Runner --urls http://localhost:5150
```

### 2. Start ASP.NET Core Web API (Port 5080)
Database migrations & Module 01 seeding run automatically on startup against `.\SQLEXPRESS`:
```powershell
dotnet run --project backend/CSharpAcademy.API --urls http://localhost:5080
```
Swagger UI: http://localhost:5080/swagger

### 3. Start Angular 20 UI (Port 4200)
```powershell
cd frontend/csharp-academy-ui
npm start
```
Open: http://localhost:4200

## Docker Deployment (Recommended for Isolated Sandbox Execution)

Ensure Docker Desktop is running, create a `.env` file with `SQL_SA_PASSWORD` and `RUNNER_API_KEY`, then run:
```powershell
docker compose up --build
```
