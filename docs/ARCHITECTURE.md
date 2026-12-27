# C# Learning Academy — Architecture Documentation

## 1. Overview

**C# Learning Academy** ek production-oriented interactive learning platform hai jo beginners ko zero se professional level tak C# sikhata hai — Hinglish explanations, English technical definitions, real-world ASP.NET Core examples, interactive **Monaco Editor**, aur isolated **real C# compilation & execution** ke saath.

## 2. Environment Inspection Summary

| Tool / Component | Detected Version | Status | Notes |
|---|---|---|---|
| Node.js | `v22.22.3` | Available | Angular 20 compatible |
| npm | `10.9.8` | Available | Ready |
| Angular CLI | `20.1.1` | Available | Angular `20.1.2`, TS `5.8.3`, RxJS `7.8.2` |
| Existing Workspace | `angular20-app` | Preserved | Untouched; new project lives inside `CSharpLearningAcademy/` |
| .NET SDKs | `8.0.417`, `10.0.404`, `11.0.100` | Available | Targeting **`net8.0` (LTS)** for wide Docker & EF Core stability |
| `dotnet-ef` CLI | `11.0.0` | Available | Verified installed globally |
| SQL Server | `2022 Express (16.0.1000.6)` | **Running** | `.\SQLEXPRESS` with Windows Integrated Auth verified |
| Docker | `25.0.3` (Compose `v2.24.5`) | **Daemon Stopped** | Client installed; Docker Desktop needs to be started for container execution |

## 3. Compatibility Decisions

1. **Non-destructive Workspace Layout**: Existing `angular20-app` starter project root mein untouched hai. Poora platform `CSharpLearningAcademy/` folder mein isolate kiya gaya hai.
2. **Backend Target Framework (`net8.0`)**: Machine par .NET 8, 10, aur 11 teeno SDKs installed hain. `net8.0` (LTS) choose kiya gaya hai kyunki:
   - `mcr.microsoft.com/dotnet/sdk:8.0` aur `aspnet:8.0` official Docker images rock-solid aur widely deployed hain.
   - EF Core `8.0.11`, SQL Server provider, aur Swashbuckle `6.9.0` completely compatible hain.
3. **Angular 20 + Monaco Editor**: Custom standalone Angular 20 wrapper component (`MonacoEditorComponent`) banaya gaya hai direct `monaco-editor` package ke saath — taaki Angular 20 Signals + **Zoneless Change Detection** ke saath zero third-party compatibility issues hon.
4. **SQL Server Connectivity**: Local development mein `.\SQLEXPRESS` (`Trusted_Connection=True;TrustServerCertificate=True`) use hota hai; production/Docker mein environment variables se connection string inject hoti hai (zero hardcoded secrets).

## 4. High-Level System Architecture

```mermaid
flowchart LR
    UI["Angular 20 UI\n(Monaco Editor + Signals)"] -->|HTTPS / REST JSON| API["CSharpAcademy.API\n(ASP.NET Core 8 Web API)"]
    API -->|EF Core 8| DB[("SQL Server 2022\nCSharpLearningAcademy")]
    API -->|Internal HTTP + Shared Key| RUNNER["CSharpAcademy.Runner\n(Isolated Execution Service)"]
    RUNNER -->|No Network / Read-Only / Limits| SANDBOX["Dotnet Sandbox\n(Pre-warmed Offline Template)"]
```

## 5. Folder Structure

```text
CSharpLearningAcademy/
├── frontend/
│   └── csharp-academy-ui/              # Angular 20 Standalone + Signals + Bootstrap 5 + Monaco
│       └── src/app/
│           ├── core/
│           │   ├── Constant/           # API endpoints, app constants
│           │   ├── Enums/              # DifficultyLevel, ExecutionStatus, etc.
│           │   ├── Guards/             # Route guards (auth-ready)
│           │   ├── Interceptors/       # HTTP error & correlation interceptors
│           │   ├── Models/             # Typed DTO interfaces
│           │   └── Services/           # Module, Lesson, Execution, Exercise, Quiz, Progress, Theme
│           ├── shared/
│           │   ├── components/         # MonacoEditor, CodeExampleCard, OutputConsole, Navbar, Sidebar
│           │   ├── directives/         # Click-outside / utility directives
│           │   └── pipes/              # Safe formatting & duration pipes
│           ├── Pages/
│           │   ├── dashboard/
│           │   ├── tutorials/
│           │   ├── code-playground/
│           │   ├── exercises/
│           │   ├── quizzes/
│           │   └── progress/
│           └── app.routes.ts
├── backend/
│   ├── CSharpLearningAcademy.sln
│   ├── CSharpAcademy.Models/           # Entities, Enums, DTOs, ApiResponse<T>
│   ├── CSharpAcademy.Data/             # AppDbContext, Fluent Configurations, Migrations, Module 01 Seed
│   ├── CSharpAcademy.Services/         # Business Logic & Runner HTTP Client
│   ├── CSharpAcademy.API/              # REST API, Middleware, Rate Limiting, Global Exception Handling
│   └── CSharpAcademy.Runner/           # Isolated Real C# Compilation & Execution Service
├── infrastructure/
│   ├── docker/                         # Hardened Dockerfiles (API, Runner, Sandbox, UI)
│   └── database/                       # Schema overview SQL script
├── docs/                               # Architecture, Roadmap, Security docs
└── docker-compose.yml
```

## 6. Clean Separation of Concerns

- **Controllers (`CSharpAcademy.API`)**: Sirf HTTP routing, model validation, status codes aur `ApiResponse<T>` wrapping. Koi direct DB ya business logic nahi.
- **Services (`CSharpAcademy.Services`)**: Core business logic, DTO mapping, quiz scoring, exercise validation, progress tracking, runner orchestration.
- **Data (`CSharpAcademy.Data`)**: EF Core `AppDbContext`, normalized entity configurations (`IEntityTypeConfiguration<T>`), `AsNoTracking()` read queries, migrations aur complete Module 01 seed data.
- **Runner (`CSharpAcademy.Runner`)**: Completely separate service — **main API process kabhi user-submitted C# code execute nahi karta**.

## 7. Database Schema (Normalized)

1. `CourseModules` — Course curriculum modules (Modules 01–19 catalog, Module 01 fully published).
2. `Lessons` — Complete Hinglish + English teaching content structured across all 19 sections.
3. `LessonExamples` — 3+ runnable real-world examples per lesson (Employee Mgmt, Auth, Inventory, E-commerce).
4. `PracticeExercises` — Coding exercises with starter code, expected output, hints & difficulty.
5. `QuizQuestions` — Multiple-choice questions with explanations.
6. `QuizOptions` — Options linked to each question with `IsCorrect`.
7. `Users` — Learner accounts (password hashed via PBKDF2 / salted hash — never plain text).
8. `UserProgress` — Per-user lesson completion & time tracking.
9. `CodeSubmissions` — Audit log of code execution attempts, status, duration, exit code.
10. `UserQuizAttempts` — Quiz attempt history, scores & answers.
