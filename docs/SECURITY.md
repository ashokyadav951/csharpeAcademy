# C# Learning Academy — Code Execution Security Architecture

> [!CAUTION]
> **Critical Rule**: User-submitted arbitrary C# code MUST NEVER be compiled or executed inside the `CSharpAcademy.API` process or on a host machine with database/network/filesystem privileges.

## 1. Defense-in-Depth Layers

| Layer | Control Implemented | Where Enforced |
|---|---|---|
| **Process Isolation** | Separate `CSharpAcademy.Runner` microservice; API never spawns `dotnet` or Roslyn. | Architecture + DI |
| **Container Isolation** | Runner & ephemeral sandbox Dockerfiles with zero access to host FS or Docker socket. | `infrastructure/docker/Dockerfile.runner`, `Dockerfile.sandbox` |
| **Network Isolation** | `network_mode: none` / internal-only bridge with no internet egress. | `docker-compose.yml` |
| **Privilege Drop** | Non-root user (`appuser` UID `1000`), `cap_drop: [ALL]`, `no-new-privileges: true`. | `Dockerfile.runner`, `docker-compose.yml` |
| **Read-Only Filesystem** | `read_only: true` root filesystem; only a bounded `tmpfs` (`/tmp:rw,noexec=false,nosuid,size=64m`) is writable per job. | `docker-compose.yml` |
| **No Secrets / No DB** | Runner has zero SQL Server credentials, zero JWT secrets, zero API keys. | Environment separation |
| **Auth Between API & Runner** | Internal shared header `X-Runner-Key` verified using constant-time comparison (`CryptographicOperations.FixedTimeEquals`). | `RunnerAuthMiddleware` |
| **Resource Limits** | Memory (`512m`), CPU (`1.0`), PIDs limit (`64`), wall-clock timeout (default 10s compile + 5s run). | `docker-compose.yml` + `RunnerExecutionService` |
| **Environment Stripping** | Child `dotnet` process starts with cleared environment variables (only minimal `DOTNET_*` / `HOME` / `PATH`). | `RunnerExecutionService` |
| **Output & Request Caps** | Max source code size (`64 KB`), max stdout (`64 KB`), max stderr (`32 KB`), truncation notice appended. | API Validation + Runner |
| **Input & Rate Limiting** | Per-IP fixed-window rate limit on `/api/code/execute` + `MaxConcurrency` semaphore inside Runner. | ASP.NET Core RateLimiter |
| **Audit Logging** | Every execution request records timestamp, length, status, exit code, and duration in `CodeSubmissions`. | `CodeExecutionService` |
| **Workspace Cleanup** | Each submission gets an isolated temp directory `job-{guid}` deleted in a `finally` block. | `RunnerExecutionService` |

## 2. Production Hardening Checklist (Before Public Deployment)

> [!WARNING]
> **Status**: Security architecture is designed and implemented in code and Docker Compose. Because Docker Desktop daemon is **currently stopped** on this workstation, container-escape and cgroup resource-exhaustion penetration tests have **NOT** yet been executed. Do NOT claim production security certification until these tests pass in your Docker/Kubernetes environment:

- [ ] Infinite loop test (`while (true) { }`) killed within configured timeout.
- [ ] Memory bomb test (`new byte[2_000_000_000]`) terminated by cgroup OOM without affecting API.
- [ ] Fork/thread bomb test (`Parallel.For` / `Process.Start`) bounded by `pids_limit`.
- [ ] Output flood test (`while (true) Console.WriteLine("A")`) truncated cleanly.
- [ ] Network egress test (`HttpClient.GetStringAsync("https://example.com")`) fails immediately.
- [ ] Host filesystem & env probe test (`Directory.GetFiles("/")`, `Environment.GetEnvironmentVariables()`) reveals no secrets or host paths.
- [ ] Run with a hardened runtime sandbox such as **gVisor (`runsc`)** or **Kata Containers** in multi-tenant cloud production.
