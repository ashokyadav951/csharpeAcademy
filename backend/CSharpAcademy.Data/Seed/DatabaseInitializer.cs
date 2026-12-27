using System.Security.Cryptography;
using System.Text.Json;
using CSharpAcademy.Models.DTOs;
using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace CSharpAcademy.Data.Seed;

public static class SeedHelpers
{
    public static string Json<T>(T value) => JsonSerializer.Serialize(value);

    public static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public static LineExplanationDto Line(string line, string explanation) =>
        new() { Line = line, Explanation = explanation };

    public static CommonMistakeDto Mistake(string title, string wrong, string fix, string explanation) =>
        new() { Title = title, WrongCode = wrong, FixCode = fix, Explanation = explanation };

    public static LessonExample Example(string title, string category, string desc, string code, string output, int order, bool isProd = false) =>
        new()
        {
            Title = title,
            Category = category,
            DescriptionHinglish = desc,
            Code = code,
            ExpectedOutput = output,
            OrderIndex = order,
            IsProductionStyle = isProd
        };

    public static PracticeExercise Exercise(string title, string problem, string starter, string solution, string expectedOutput, string hint, int order, int points = 10, DifficultyLevel level = DifficultyLevel.Beginner) =>
        new()
        {
            Title = title,
            ProblemStatementHinglish = problem,
            StarterCode = starter,
            SolutionCode = solution,
            ExpectedOutput = expectedOutput,
            HintHinglish = hint,
            OrderIndex = order,
            Points = points,
            DifficultyLevel = level,
            IsActive = true
        };

    public static QuizQuestion Question(string text, string explanation, int order, params (string Text, bool Correct)[] options)
    {
        var q = new QuizQuestion
        {
            QuestionText = text,
            ExplanationHinglish = explanation,
            OrderIndex = order,
            Points = 5,
            IsActive = true
        };
        for (int i = 0; i < options.Length; i++)
        {
            q.Options.Add(new QuizOption
            {
                OptionText = options[i].Text,
                IsCorrect = options[i].Correct,
                OrderIndex = i + 1
            });
        }
        return q;
    }

    public static QuizQuestion QuestionWithCode(string text, string codeSnippet, string explanation, int order, params (string Text, bool Correct)[] options)
    {
        var q = Question(text, explanation, order, options);
        q.CodeSnippet = codeSnippet;
        return q;
    }
}

public static class DatabaseInitializer
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        // 1. Seed default learner user if not present (PBKDF2 hashed, never plaintext)
        if (!await db.Users.AnyAsync(u => u.Email == "learner@csharpacademy.local"))
        {
            db.Users.Add(new User
            {
                FullName = "Demo Learner",
                Email = "learner@csharpacademy.local",
                // Random generated local dev hash — login auth UI comes in Phase 5
                PasswordHash = SeedHelpers.HashPassword(Guid.NewGuid().ToString("N")),
                Role = "Learner",
                IsActive = true
            });
            await db.SaveChangesAsync();
        }

        // 2. Seed all 19 Course Modules catalog (Module 01 fully published)
        if (!await db.CourseModules.AnyAsync())
        {
            db.CourseModules.AddRange(ModuleCatalogSeeder.GetModules());
            await db.SaveChangesAsync();
        }

        // 3. Seed Module 01: C# Introduction and Syntax (All 15 complete lessons)
        var module01 = await db.CourseModules.FirstAsync(m => m.Slug == "csharp-introduction-and-syntax");
        var existingSlugs = (await db.Lessons
            .Where(l => l.ModuleId == module01.Id)
            .Select(l => l.Slug)
            .ToListAsync()).ToHashSet();

        var allModule01Lessons = Module01Part1Seeder.GetLessons(module01.Id)
            .Concat(Module01Part2Seeder.GetLessons(module01.Id))
            .Concat(Module01Part3Seeder.GetLessons(module01.Id))
            .ToList();

        var missingLessons = allModule01Lessons.Where(l => !existingSlugs.Contains(l.Slug)).ToList();
        if (missingLessons.Count > 0)
        {
            db.Lessons.AddRange(missingLessons);
            await db.SaveChangesAsync();
        }

        // 4. Seed Module 02: Variables and Constants (All 7 complete lessons — Module 01 untouched)
        var module02 = await db.CourseModules.FirstAsync(m => m.Slug == "variables-and-constants");
        if (!module02.IsPublished)
        {
            module02.IsPublished = true;
            await db.SaveChangesAsync();
        }

        var existingM2Slugs = (await db.Lessons
            .Where(l => l.ModuleId == module02.Id)
            .Select(l => l.Slug)
            .ToListAsync()).ToHashSet();

        var allModule02Lessons = Module02VariablesPart1Seeder.GetLessons(module02.Id)
            .Concat(Module02VariablesPart2Seeder.GetLessons(module02.Id))
            .ToList();

        var missingM2Lessons = allModule02Lessons.Where(l => !existingM2Slugs.Contains(l.Slug)).ToList();
        if (missingM2Lessons.Count > 0)
        {
            db.Lessons.AddRange(missingM2Lessons);
            await db.SaveChangesAsync();
        }

        // 5. Seed Module 03: C# Data Types (All 10 complete lessons — Modules 01 & 02 untouched)
        var module03 = await db.CourseModules.FirstAsync(m => m.ModuleCode == "03");
        if (!module03.IsPublished)
        {
            module03.IsPublished = true;
            await db.SaveChangesAsync();
        }

        var existingM3Slugs = (await db.Lessons
            .Where(l => l.ModuleId == module03.Id)
            .Select(l => l.Slug)
            .ToListAsync()).ToHashSet();

        var allModule03Lessons = Module03DataTypesPart1Seeder.GetLessons(module03.Id)
            .Concat(Module03DataTypesPart2Seeder.GetLessons(module03.Id))
            .ToList();

        var missingM3Lessons = allModule03Lessons.Where(l => !existingM3Slugs.Contains(l.Slug)).ToList();
        if (missingM3Lessons.Count > 0)
        {
            db.Lessons.AddRange(missingM3Lessons);
            await db.SaveChangesAsync();
        }

        // 6. Seed Module 04: C# Type Casting (All 10 complete lessons — Modules 01–03 untouched)
        var module04 = await db.CourseModules.FirstAsync(m => m.ModuleCode == "04");
        if (!module04.IsPublished)
        {
            module04.IsPublished = true;
            await db.SaveChangesAsync();
        }

        var existingM4Slugs = (await db.Lessons
            .Where(l => l.ModuleId == module04.Id)
            .Select(l => l.Slug)
            .ToListAsync()).ToHashSet();

        var allModule04Lessons = Module04TypeCastingPart1Seeder.GetLessons(module04.Id)
            .Concat(Module04TypeCastingPart2Seeder.GetLessons(module04.Id))
            .ToList();

        var missingM4Lessons = allModule04Lessons.Where(l => !existingM4Slugs.Contains(l.Slug)).ToList();
        if (missingM4Lessons.Count > 0)
        {
            db.Lessons.AddRange(missingM4Lessons);
            await db.SaveChangesAsync();
        }

        // 7. Seed Module 05: C# Operators (11 lessons; publish only after all lesson content is present)
        var module05 = await db.CourseModules.FirstAsync(m => m.ModuleCode == "05");
        var existingM5Slugs = (await db.Lessons
            .Where(l => l.ModuleId == module05.Id)
            .Select(l => l.Slug)
            .ToListAsync()).ToHashSet();

        var allModule05Lessons = Module05OperatorsSeeder.GetLessons(module05.Id);
        var missingM5Lessons = allModule05Lessons.Where(l => !existingM5Slugs.Contains(l.Slug)).ToList();
        if (missingM5Lessons.Count > 0)
        {
            db.Lessons.AddRange(missingM5Lessons);
            await db.SaveChangesAsync();
        }

        // Publish only when all 11 expected lessons exist; preserve any existing lesson/progress rows.
        var seededM5Count = await db.Lessons.CountAsync(l => l.ModuleId == module05.Id);
        if (seededM5Count >= allModule05Lessons.Count && !module05.IsPublished)
        {
            module05.IsPublished = true;
            await db.SaveChangesAsync();
        }
    }
}

public static class ModuleCatalogSeeder
{
    public static List<CourseModule> GetModules() => new()
    {
        new() { ModuleCode = "01", Title = "C# Introduction and Syntax", Slug = "csharp-introduction-and-syntax", Description = "C# aur .NET fundamentals se lekar pehla program, syntax rules, Console I/O, comments, case sensitivity aur top-level statements tak poora foundation.", IconClass = "bi-code-slash", DifficultyLevel = DifficultyLevel.Beginner, OrderIndex = 1, EstimatedHours = 6, IsPublished = true },
        new() { ModuleCode = "02", Title = "Variables and Constants", Slug = "variables-and-constants", Description = "Variables, naming conventions, var, const, readonly aur variable scope ko real-world apps ke saath samjhein.", IconClass = "bi-box", DifficultyLevel = DifficultyLevel.Beginner, OrderIndex = 2, EstimatedHours = 3, IsPublished = false },
        new() { ModuleCode = "03", Title = "Data Types", Slug = "data-types", Description = "int, long, float, double, decimal, char, string, bool, nullable types aur value vs reference types.", IconClass = "bi-123", DifficultyLevel = DifficultyLevel.Beginner, OrderIndex = 3, EstimatedHours = 4, IsPublished = false },
        new() { ModuleCode = "04", Title = "Type Casting", Slug = "type-casting", Description = "Implicit/explicit conversion, Convert, Parse, TryParse, boxing aur unboxing.", IconClass = "bi-arrow-left-right", DifficultyLevel = DifficultyLevel.Beginner, OrderIndex = 4, EstimatedHours = 3, IsPublished = false },
        new() { ModuleCode = "05", Title = "Operators", Slug = "operators", Description = "Arithmetic, assignment, comparison, logical, ternary, null-coalescing aur operator precedence.", IconClass = "bi-calculator", DifficultyLevel = DifficultyLevel.Beginner, OrderIndex = 5, EstimatedHours = 3, IsPublished = false },
        new() { ModuleCode = "06", Title = "Strings and Math", Slug = "strings-and-math", Description = "String methods, interpolation, formatting, StringBuilder aur Math helper methods.", IconClass = "bi-fonts", DifficultyLevel = DifficultyLevel.Beginner, OrderIndex = 6, EstimatedHours = 4, IsPublished = false },
        new() { ModuleCode = "07", Title = "Conditions", Slug = "conditions", Description = "if, else, else if, nested if, switch, switch expressions aur pattern matching.", IconClass = "bi-signpost-split", DifficultyLevel = DifficultyLevel.Beginner, OrderIndex = 7, EstimatedHours = 4, IsPublished = false },
        new() { ModuleCode = "08", Title = "Loops", Slug = "loops", Description = "for, while, do-while, foreach, break, continue aur nested loops.", IconClass = "bi-arrow-repeat", DifficultyLevel = DifficultyLevel.Beginner, OrderIndex = 8, EstimatedHours = 4, IsPublished = false },
        new() { ModuleCode = "09", Title = "Arrays and Collections", Slug = "arrays-and-collections", Description = "Arrays, multidimensional arrays, List, Dictionary, HashSet, Queue aur Stack.", IconClass = "bi-collection", DifficultyLevel = DifficultyLevel.Intermediate, OrderIndex = 9, EstimatedHours = 6, IsPublished = false },
        new() { ModuleCode = "10", Title = "Methods", Slug = "methods", Description = "Method declaration, parameters, return values, ref, out, params, overloading aur expression-bodied methods.", IconClass = "bi-gear", DifficultyLevel = DifficultyLevel.Intermediate, OrderIndex = 10, EstimatedHours = 5, IsPublished = false },
        new() { ModuleCode = "11", Title = "Object-Oriented Programming", Slug = "object-oriented-programming", Description = "Classes, objects, constructors, encapsulation, inheritance, polymorphism, abstraction, interfaces aur static/sealed.", IconClass = "bi-diagram-3", DifficultyLevel = DifficultyLevel.Intermediate, OrderIndex = 11, EstimatedHours = 10, IsPublished = false },
        new() { ModuleCode = "12", Title = "Advanced C#", Slug = "advanced-csharp", Description = "Generics, delegates, events, lambdas, extension methods, records, structs, enums aur nullable reference types.", IconClass = "bi-cpu", DifficultyLevel = DifficultyLevel.Advanced, OrderIndex = 12, EstimatedHours = 8, IsPublished = false },
        new() { ModuleCode = "13", Title = "Exception Handling", Slug = "exception-handling", Description = "try, catch, finally, throw, custom exceptions aur production error handling best practices.", IconClass = "bi-shield-exclamation", DifficultyLevel = DifficultyLevel.Intermediate, OrderIndex = 13, EstimatedHours = 4, IsPublished = false },
        new() { ModuleCode = "14", Title = "LINQ", Slug = "linq", Description = "Where, Select, OrderBy, GroupBy, Join, FirstOrDefault, Any, All, Count aur Aggregate.", IconClass = "bi-funnel", DifficultyLevel = DifficultyLevel.Intermediate, OrderIndex = 14, EstimatedHours = 6, IsPublished = false },
        new() { ModuleCode = "15", Title = "Asynchronous Programming", Slug = "asynchronous-programming", Description = "Task, async, await, Task<T>, CancellationToken aur async API calls.", IconClass = "bi-lightning-charge", DifficultyLevel = DifficultyLevel.Advanced, OrderIndex = 15, EstimatedHours = 5, IsPublished = false },
        new() { ModuleCode = "16", Title = "File Handling", Slug = "file-handling", Description = "File, Directory, StreamReader, StreamWriter aur JSON serialization.", IconClass = "bi-file-earmark-code", DifficultyLevel = DifficultyLevel.Intermediate, OrderIndex = 16, EstimatedHours = 4, IsPublished = false },
        new() { ModuleCode = "17", Title = "Database Programming", Slug = "database-programming", Description = "SQL Server, ADO.NET basics, Entity Framework Core, DbContext, CRUD, migrations aur relationships.", IconClass = "bi-database", DifficultyLevel = DifficultyLevel.Advanced, OrderIndex = 17, EstimatedHours = 8, IsPublished = false },
        new() { ModuleCode = "18", Title = "ASP.NET Core", Slug = "asp-net-core", Description = "Web API fundamentals, controllers, routing, DI, middleware, DTOs, JWT auth, repository pattern aur logging.", IconClass = "bi-server", DifficultyLevel = DifficultyLevel.Professional, OrderIndex = 18, EstimatedHours = 12, IsPublished = false },
        new() { ModuleCode = "19", Title = "Professional Projects", Slug = "professional-projects", Description = "Employee Management API, Auth API, Inventory, E-commerce Product API aur Angular + .NET full-stack apps.", IconClass = "bi-rocket-takeoff", DifficultyLevel = DifficultyLevel.Professional, OrderIndex = 19, EstimatedHours = 15, IsPublished = false }
    };
}
