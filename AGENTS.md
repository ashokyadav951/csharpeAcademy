# Project Rules — C# Learning Academy

## Backend Execution
- Do NOT start, stop, or restart the ASP.NET Core backend (`CSharpAcademy.API`) or C# Runner (`CSharpAcademy.Runner`) automatically via CLI (`dotnet run`, etc.).
- Whenever the backend or runner needs to be running (for API tests, seeding, or browser QA), pause and ask the user to start it manually from Visual Studio.
- Assume the Angular frontend is started manually by the user on `http://localhost:4200/`.


## Frontend Execution
- Do NOT start another `ng serve` instance (e.g., port `4201`) when the user already has Angular running on `http://localhost:4200/`.

## Git & Database Safety
- Do NOT commit, push, merge, force-push, or switch Git branches without explicit approval.
- Do NOT reset, drop, truncate, or delete SQL Server data (`UserProgress`, `UserQuizAttempts`, or existing modules/lessons).
- Always keep `AUTO_CLOSE OFF` on `CSharpLearningAcademy` in SQL Server Express.

## Curriculum & Seeding Rules
- Never modify already-published modules, lesson IDs, examples, exercises, or quizzes unless explicitly asked.
- Before adding a new module, always inspect `CourseModules` and check `Lessons.Slug` for collisions (unique constraint).
- Use idempotent, slug-based seeders (`ModuleXX...Part1Seeder.cs`, `Part2Seeder.cs`) and publish a module only after all content is verified.
- Never hardcode lesson content or total module/lesson counts in Angular — load dynamically from SQL Server via APIs.
- Keep teaching explanations in beginner-friendly Hinglish and technical terms/code in English.
- Use `CultureInfo.InvariantCulture` for decimal/currency output and `ReplaceLineEndings("\n")` when checking multi-line string lengths.
- Balance quiz correct-answer positions evenly across options 1–4.

## Performance & Execution Guardrails
- Keep EF Core queries flat (avoid multi-collection `Include` joins over `NVARCHAR(MAX)` columns to prevent SQL Server Express `RESOURCE_SEMAPHORE` waits).
- Always verify examples/exercises on the real C# Runner — never fake or hardcode output.
- Run heavy `dotnet` builds and Runner bulk tests sequentially (not in parallel) to avoid local OOM crashes.
- Do NOT run Docker security verification unless explicitly requested.
- In final reports, mark every check strictly as `PASS`, `FAIL`, or `NOT VERIFIED` based on actual execution evidence.