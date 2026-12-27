# C# Learning Academy — Implementation Roadmap

## Phase 1: Foundation & Database Setup
- [x] Inspect development environment (Node 22, Angular 20, .NET 8/10/11, SQL Server 2022 Express, Docker 25).
- [x] Document architecture, security strategy & compatibility decisions.
- [ ] Create multi-project .NET 8 solution (`Models`, `Data`, `Services`, `API`, `Runner`).
- [ ] Create normalized EF Core entities, Fluent API configurations & `AppDbContext`.
- [ ] Configure SQL Server connection (`.\SQLEXPRESS` for local dev via config; env vars in Docker).
- [ ] Create and apply initial EF Core migration.

## Phase 2: Module 01 Seed Data, REST API & Tutorial UI
- [ ] Seed complete **Module 01: C# Introduction and Syntax** (all 15 topics, full Hinglish teaching structure, 3+ real-world examples each, exercises & quizzes).
- [ ] Implement course curriculum catalog entries (Modules 02–19 marked as upcoming so roadmap is visible).
- [ ] Build REST APIs (`modules`, `lessons`, `examples`, `exercises`, `quiz`, `progress`, `code/execute`).
- [ ] Add Global Exception Handling middleware, Request Logging, Rate Limiting, CORS & Validation.
- [ ] Scaffold Angular 20 standalone app with exact folder structure, Bootstrap 5, Bootstrap Icons, light/dark theme toggle.
- [ ] Build W3Schools/Microsoft Learn-inspired 3-column tutorial layout (Sidebar + Main Content + Right TOC Panel).

## Phase 3: Interactive Monaco Editor & Isolated Code Runner
- [ ] Build standalone `MonacoEditorComponent` with C# syntax highlighting, auto-indent, bracket matching, themes, Copy, Reset, Run (`Ctrl+Enter`), and sample switcher.
- [ ] Build `CSharpAcademy.Runner` isolated compilation & execution service using pre-warmed offline `.NET` template (`dotnet build --no-restore` + execution with strict timeout, output limit, memory/process safeguards, stripped environment variables, temp workspace cleanup).
- [ ] Create hardened Dockerfiles (`Dockerfile.api`, `Dockerfile.runner`, `Dockerfile.sandbox`, `Dockerfile.ui`) and `docker-compose.yml` with network isolation, non-root user, read-only rootfs, `cap_drop: ALL`, `no-new-privileges`, CPU/RAM/PID limits.
- [ ] Verify honest error handling when Docker/Runner is unreachable (never fake execution output).

## Phase 4: Exercises, Quizzes & Progress Tracking
- [ ] Interactive Practice Exercises page with Monaco Editor, hints, real execution verification against expected output, and submission feedback.
- [ ] Interactive Quiz engine with immediate Hinglish explanations, score calculation, attempt persistence.
- [ ] Learner Progress dashboard using Angular Signals & `computed()` derived metrics backed by SQL Server.

## Phase 5: Hardening, Auth & Verification (Next Milestones)
- [ ] JWT Authentication & Registration UI with BCrypt/PBKDF2 password hashing and route guards.
- [ ] Full container security testing (fork bombs, infinite loops, filesystem escape, network egress probes) once Docker Desktop daemon is active.
- [ ] Expand Modules 02–19 incrementally following the same Module 01 quality bar.
- [ ] Automated unit & integration tests (xUnit + Karma/Jasmine).
