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

        // 8. Seed Module 06: Strings and Math (12 lessons; Modules 01–05 untouched)
        var module06 = await db.CourseModules.FirstAsync(m => m.ModuleCode == "06");
        var existingM6Slugs = (await db.Lessons
            .Where(l => l.ModuleId == module06.Id)
            .Select(l => l.Slug)
            .ToListAsync()).ToHashSet();

        var allModule06Lessons = Module06MathStringsPart1Seeder.GetLessons(module06.Id)
            .Concat(Module06MathStringsPart2Seeder.GetLessons(module06.Id))
            .ToList();

        var missingM6Lessons = allModule06Lessons.Where(l => !existingM6Slugs.Contains(l.Slug)).ToList();
        if (missingM6Lessons.Count > 0)
        {
            db.Lessons.AddRange(missingM6Lessons);
            await db.SaveChangesAsync();
        }

        // Publish only when all 12 expected lessons exist; preserve any existing lesson/progress rows.
        var seededM6Count = await db.Lessons.CountAsync(l => l.ModuleId == module06.Id);
        if (seededM6Count >= allModule06Lessons.Count && !module06.IsPublished)
        {
            module06.IsPublished = true;
            await db.SaveChangesAsync();
        }

        // 9. Seed Module 07: C# If...Else (10 lessons; reuse existing ModuleId=7; Modules 01–06 untouched)
        var module07 = await db.CourseModules.FirstAsync(m => m.ModuleCode == "07");
        if (module07.Title != "C# If...Else" || module07.Slug != "if-else")
        {
            module07.Title = "C# If...Else";
            module07.Slug = "if-else";
            module07.Description = "if, else, else-if ladder, nested if, comparison/logical conditions, ternary operator aur Employee Salary & Bonus Calculator challenge.";
            await db.SaveChangesAsync();
        }

        var existingM7Slugs = (await db.Lessons
            .Where(l => l.ModuleId == module07.Id)
            .Select(l => l.Slug)
            .ToListAsync()).ToHashSet();

        var allModule07Lessons = Module07IfElsePart1Seeder.GetLessons(module07.Id)
            .Concat(Module07IfElsePart2Seeder.GetLessons(module07.Id))
            .ToList();

        var missingM7Lessons = allModule07Lessons.Where(l => !existingM7Slugs.Contains(l.Slug)).ToList();
        if (missingM7Lessons.Count > 0)
        {
            db.Lessons.AddRange(missingM7Lessons);
            await db.SaveChangesAsync();
        }

        // Publish only when all 10 expected lessons exist; preserve any existing lesson/progress rows.
        var seededM7Count = await db.Lessons.CountAsync(l => l.ModuleId == module07.Id);
        if (seededM7Count >= allModule07Lessons.Count && !module07.IsPublished)
        {
            module07.IsPublished = true;
            await db.SaveChangesAsync();
        }

        // 10. Seed Module 08: C# Booleans (10 lessons; reuse existing ModuleId=8; Modules 01–07 untouched)
        var module08 = await db.CourseModules.FirstAsync(m => m.ModuleCode == "08");
        if (module08.Title != "C# Booleans" || module08.Slug != "booleans")
        {
            module08.Title = "C# Booleans";
            module08.Slug = "booleans";
            module08.IconClass = "bi-toggle-on";
            module08.Description = "System.Boolean internals, bool.TryParse, nullable bool?, De Morgan laws, short-circuit &&/||/!, Boolean predicate methods aur User Login & Access Eligibility challenge.";
            await db.SaveChangesAsync();
        }

        var existingM8Slugs = (await db.Lessons
            .Where(l => l.ModuleId == module08.Id)
            .Select(l => l.Slug)
            .ToListAsync()).ToHashSet();

        var allModule08Lessons = Module08BooleansPart1Seeder.GetLessons(module08.Id)
            .Concat(Module08BooleansPart2Seeder.GetLessons(module08.Id))
            .ToList();

        var missingM8Lessons = allModule08Lessons.Where(l => !existingM8Slugs.Contains(l.Slug)).ToList();
        if (missingM8Lessons.Count > 0)
        {
            db.Lessons.AddRange(missingM8Lessons);
            await db.SaveChangesAsync();
        }

        // Publish only when all 10 expected lessons exist; preserve any existing lesson/progress rows.
        var seededM8Count = await db.Lessons.CountAsync(l => l.ModuleId == module08.Id);
        if (seededM8Count >= allModule08Lessons.Count && !module08.IsPublished)
        {
            module08.IsPublished = true;
            await db.SaveChangesAsync();
        }

        // 11. Seed Module 09: C# Switch (10 lessons; preserve existing unpublished catalog rows)
        var module09 = await db.CourseModules.FirstOrDefaultAsync(m => m.Slug == "switch");
        if (module09 is null)
        {
            // Shift unpublished placeholders (OrderIndex >= 9) up by +1 in-place without deleting any IDs.
            var toShift = await db.CourseModules
                .Where(m => !m.IsPublished && m.OrderIndex >= 9)
                .OrderByDescending(m => m.OrderIndex)
                .ToListAsync();

            foreach (var mod in toShift)
            {
                mod.OrderIndex += 1;
                mod.ModuleCode = mod.OrderIndex.ToString("D2");
            }
            if (toShift.Count > 0)
            {
                await db.SaveChangesAsync();
            }

            module09 = new CourseModule
            {
                ModuleCode = "09",
                Title = "C# Switch",
                Slug = "switch",
                Description = "Classic switch statement, grouped cases, strings/chars, enums, modern switch expressions, pattern matching, when guards aur Order Status & Fee Router challenge.",
                IconClass = "bi-signpost-split",
                DifficultyLevel = DifficultyLevel.Beginner,
                OrderIndex = 9,
                EstimatedHours = 4,
                IsPublished = false
            };
            db.CourseModules.Add(module09);
            await db.SaveChangesAsync();
        }

        var existingM9Slugs = (await db.Lessons
            .Where(l => l.ModuleId == module09.Id)
            .Select(l => l.Slug)
            .ToListAsync()).ToHashSet();

        var allModule09Lessons = Module09SwitchPart1Seeder.GetLessons(module09.Id)
            .Concat(Module09SwitchPart2Seeder.GetLessons(module09.Id))
            .ToList();

        var missingM9Lessons = allModule09Lessons.Where(l => !existingM9Slugs.Contains(l.Slug)).ToList();
        if (missingM9Lessons.Count > 0)
        {
            db.Lessons.AddRange(missingM9Lessons);
            await db.SaveChangesAsync();
        }

        // Publish only when all 10 expected lessons exist; preserve any existing lesson/progress rows.
        var seededM9Count = await db.Lessons.CountAsync(l => l.ModuleId == module09.Id);
        if (seededM9Count >= allModule09Lessons.Count && !module09.IsPublished)
        {
            module09.IsPublished = true;
            await db.SaveChangesAsync();
        }

        // 12. Seed Module 10: C# While Loop (10 lessons; preserve existing unpublished catalog rows)
        var module10 = await db.CourseModules.FirstOrDefaultAsync(m => m.Slug == "while-loop");
        if (module10 is null)
        {
            // Shift unpublished placeholders (OrderIndex >= 10) up by +1 in-place without deleting any IDs.
            var toShiftM10 = await db.CourseModules
                .Where(m => !m.IsPublished && m.OrderIndex >= 10)
                .OrderByDescending(m => m.OrderIndex)
                .ToListAsync();

            foreach (var mod in toShiftM10)
            {
                mod.OrderIndex += 1;
                mod.ModuleCode = mod.OrderIndex.ToString("D2");
            }
            if (toShiftM10.Count > 0)
            {
                await db.SaveChangesAsync();
            }

            module10 = new CourseModule
            {
                ModuleCode = "10",
                Title = "C# While Loop",
                Slug = "while-loop",
                Description = "Loops intro, while loop execution flow, increment/decrement, infinite loop prevention, user input validation, counters/accumulators, nested while loops aur Number Guessing Game challenge.",
                IconClass = "bi-arrow-repeat",
                DifficultyLevel = DifficultyLevel.Beginner,
                OrderIndex = 10,
                EstimatedHours = 4,
                IsPublished = false
            };
            db.CourseModules.Add(module10);
            await db.SaveChangesAsync();
        }

        var existingM10Slugs = (await db.Lessons
            .Where(l => l.ModuleId == module10.Id)
            .Select(l => l.Slug)
            .ToListAsync()).ToHashSet();

        var allModule10Lessons = Module10WhileLoopPart1Seeder.GetLessons(module10.Id)
            .Concat(Module10WhileLoopPart2Seeder.GetLessons(module10.Id))
            .ToList();

        var missingM10Lessons = allModule10Lessons.Where(l => !existingM10Slugs.Contains(l.Slug)).ToList();
        if (missingM10Lessons.Count > 0)
        {
            db.Lessons.AddRange(missingM10Lessons);
            await db.SaveChangesAsync();
        }

        // Publish only when all 10 expected lessons exist; preserve any existing lesson/progress rows.
        var seededM10Count = await db.Lessons.CountAsync(l => l.ModuleId == module10.Id);
        if (seededM10Count >= allModule10Lessons.Count && !module10.IsPublished)
        {
            module10.IsPublished = true;
            await db.SaveChangesAsync();
        }

        // 13. Seed Module 11: C# For Loop (10 lessons; preserve existing unpublished catalog rows)
        var module11 = await db.CourseModules.FirstOrDefaultAsync(m => m.Slug == "for-loop");
        if (module11 is null)
        {
            // Shift unpublished placeholders (OrderIndex >= 11) up by +1 in-place without deleting any IDs.
            var toShiftM11 = await db.CourseModules
                .Where(m => !m.IsPublished && m.OrderIndex >= 11)
                .OrderByDescending(m => m.OrderIndex)
                .ToListAsync();

            foreach (var mod in toShiftM11)
            {
                mod.OrderIndex += 1;
                mod.ModuleCode = mod.OrderIndex.ToString("D2");
            }
            if (toShiftM11.Count > 0)
            {
                await db.SaveChangesAsync();
            }

            module11 = new CourseModule
            {
                ModuleCode = "11",
                Title = "C# For Loop",
                Slug = "for-loop",
                Description = "For loop syntax, components, forward/reverse counting, multiple variables, nested for loops, multiplication tables, star/number patterns aur Pattern Generator challenge.",
                IconClass = "bi-arrow-clockwise",
                DifficultyLevel = DifficultyLevel.Beginner,
                OrderIndex = 11,
                EstimatedHours = 4,
                IsPublished = false
            };
            db.CourseModules.Add(module11);
            await db.SaveChangesAsync();
        }

        var existingM11Slugs = (await db.Lessons
            .Where(l => l.ModuleId == module11.Id)
            .Select(l => l.Slug)
            .ToListAsync()).ToHashSet();

        var allModule11Lessons = Module11ForLoopPart1Seeder.GetLessons(module11.Id)
            .Concat(Module11ForLoopPart2Seeder.GetLessons(module11.Id))
            .ToList();

        var missingM11Lessons = allModule11Lessons.Where(l => !existingM11Slugs.Contains(l.Slug)).ToList();
        if (missingM11Lessons.Count > 0)
        {
            db.Lessons.AddRange(missingM11Lessons);
            await db.SaveChangesAsync();
        }

        // Publish only when all 10 expected lessons exist; preserve any existing lesson/progress rows.
        var seededM11Count = await db.Lessons.CountAsync(l => l.ModuleId == module11.Id);
        if (seededM11Count >= allModule11Lessons.Count && !module11.IsPublished)
        {
            module11.IsPublished = true;
            await db.SaveChangesAsync();
        }

        // 14. Seed Module 12: C# Break and Continue (10 lessons; preserve existing unpublished catalog rows)
        var module12 = await db.CourseModules.FirstOrDefaultAsync(m => m.Slug == "break-continue");
        if (module12 is null)
        {
            // Shift unpublished placeholders (OrderIndex >= 12) up by +1 in-place without deleting any IDs.
            var toShiftM12 = await db.CourseModules
                .Where(m => !m.IsPublished && m.OrderIndex >= 12)
                .OrderByDescending(m => m.OrderIndex)
                .ToListAsync();

            foreach (var mod in toShiftM12)
            {
                mod.OrderIndex += 1;
                mod.ModuleCode = mod.OrderIndex.ToString("D2");
            }
            if (toShiftM12.Count > 0)
            {
                await db.SaveChangesAsync();
            }

            module12 = new CourseModule
            {
                ModuleCode = "12",
                Title = "C# Break and Continue",
                Slug = "break-continue",
                Description = "Break aur continue statements in while/for/nested loops, guard-clause ordering, real-world loop control aur Student Result Processing System challenge.",
                IconClass = "bi-skip-forward-circle",
                DifficultyLevel = DifficultyLevel.Beginner,
                OrderIndex = 12,
                EstimatedHours = 4,
                IsPublished = false
            };
            db.CourseModules.Add(module12);
            await db.SaveChangesAsync();
        }

        var existingM12Slugs = (await db.Lessons
            .Where(l => l.ModuleId == module12.Id)
            .Select(l => l.Slug)
            .ToListAsync()).ToHashSet();

        var allModule12Lessons = Module12BreakContinuePart1Seeder.GetLessons(module12.Id)
            .Concat(Module12BreakContinuePart2Seeder.GetLessons(module12.Id))
            .ToList();

        var missingM12Lessons = allModule12Lessons.Where(l => !existingM12Slugs.Contains(l.Slug)).ToList();
        if (missingM12Lessons.Count > 0)
        {
            db.Lessons.AddRange(missingM12Lessons);
            await db.SaveChangesAsync();
        }

        // Publish only when all 10 expected lessons exist; preserve any existing lesson/progress rows.
        var seededM12Count = await db.Lessons.CountAsync(l => l.ModuleId == module12.Id);
        if (seededM12Count >= allModule12Lessons.Count && !module12.IsPublished)
        {
            module12.IsPublished = true;
            await db.SaveChangesAsync();
        }

        // 15. Seed Module 13: C# Arrays (reuse existing placeholder ModuleId=9 / OrderIndex=13)
        var module13 = await db.CourseModules.FirstOrDefaultAsync(m => m.Id == 9 || m.Slug == "arrays-and-collections");
        if (module13 is not null)
        {
            var m13MetaChanged = false;
            if (module13.Title != "C# Arrays") { module13.Title = "C# Arrays"; m13MetaChanged = true; }
            if (module13.ModuleCode != "13") { module13.ModuleCode = "13"; m13MetaChanged = true; }
            if (module13.OrderIndex != 13) { module13.OrderIndex = 13; m13MetaChanged = true; }
            if (module13.Description != "Arrays intro, creation, indexing, length & loops, modifying elements, 1D/2D/jagged arrays, System.Array methods aur Student Marks Management challenge.")
            {
                module13.Description = "Arrays intro, creation, indexing, length & loops, modifying elements, 1D/2D/jagged arrays, System.Array methods aur Student Marks Management challenge.";
                m13MetaChanged = true;
            }
            if (m13MetaChanged) await db.SaveChangesAsync();

            var existingM13Slugs = (await db.Lessons
                .Where(l => l.ModuleId == module13.Id)
                .Select(l => l.Slug)
                .ToListAsync()).ToHashSet();

            var allModule13Lessons = Module13ArraysPart1Seeder.GetLessons(module13.Id)
                .Concat(Module13ArraysPart2Seeder.GetLessons(module13.Id))
                .ToList();

            var missingM13Lessons = allModule13Lessons.Where(l => !existingM13Slugs.Contains(l.Slug)).ToList();
            if (missingM13Lessons.Count > 0)
            {
                db.Lessons.AddRange(missingM13Lessons);
                await db.SaveChangesAsync();
            }

            var seededM13Count = await db.Lessons.CountAsync(l => l.ModuleId == module13.Id);
            if (seededM13Count >= allModule13Lessons.Count && !module13.IsPublished)
            {
                module13.IsPublished = true;
                await db.SaveChangesAsync();
            }
        }

        // 16. Seed Module 14: C# Methods (reuse existing placeholder ModuleId=10 / OrderIndex=14)
        var module14 = await db.CourseModules.FirstOrDefaultAsync(m => m.Id == 10 || m.Slug == "methods");
        if (module14 is not null)
        {
            var m14MetaChanged = false;
            if (module14.Title != "C# Methods") { module14.Title = "C# Methods"; m14MetaChanged = true; }
            if (module14.ModuleCode != "14") { module14.ModuleCode = "14"; m14MetaChanged = true; }
            if (module14.OrderIndex != 14) { module14.OrderIndex = 14; m14MetaChanged = true; }
            if (module14.Description != "Methods intro, creating/calling, parameters, return values, overloading, optional/named args, ref/out, value vs reference, static vs instance aur Calculator challenge.")
            {
                module14.Description = "Methods intro, creating/calling, parameters, return values, overloading, optional/named args, ref/out, value vs reference, static vs instance aur Calculator challenge.";
                m14MetaChanged = true;
            }
            if (m14MetaChanged) await db.SaveChangesAsync();

            var existingM14Slugs = (await db.Lessons
                .Where(l => l.ModuleId == module14.Id)
                .Select(l => l.Slug)
                .ToListAsync()).ToHashSet();

            var allModule14Lessons = Module14MethodsPart1Seeder.GetLessons(module14.Id)
                .Concat(Module14MethodsPart2Seeder.GetLessons(module14.Id))
                .ToList();

            var missingM14Lessons = allModule14Lessons.Where(l => !existingM14Slugs.Contains(l.Slug)).ToList();
            if (missingM14Lessons.Count > 0)
            {
                db.Lessons.AddRange(missingM14Lessons);
                await db.SaveChangesAsync();
            }

            var seededM14Count = await db.Lessons.CountAsync(l => l.ModuleId == module14.Id);
            if (seededM14Count >= allModule14Lessons.Count && !module14.IsPublished)
            {
                module14.IsPublished = true;
                await db.SaveChangesAsync();
            }
        }

        // 17. Seed Module 15: C# Classes (reuse existing placeholder ModuleId=11 / OrderIndex=15)
        var module15 = await db.CourseModules.FirstOrDefaultAsync(m => m.Id == 11 || m.Slug == "object-oriented-programming");
        if (module15 is not null)
        {
            var m15MetaChanged = false;
            if (module15.Title != "C# Classes") { module15.Title = "C# Classes"; m15MetaChanged = true; }
            if (module15.ModuleCode != "15") { module15.ModuleCode = "15"; m15MetaChanged = true; }
            if (module15.OrderIndex != 15) { module15.OrderIndex = 15; m15MetaChanged = true; }
            if (module15.Description != "Classes & objects, new/object initializers, fields & properties, instance methods, constructors, overloading & this, access modifiers, static members, encapsulation aur Employee Management challenge.")
            {
                module15.Description = "Classes & objects, new/object initializers, fields & properties, instance methods, constructors, overloading & this, access modifiers, static members, encapsulation aur Employee Management challenge.";
                m15MetaChanged = true;
            }
            if (m15MetaChanged) await db.SaveChangesAsync();

            var existingM15Slugs = (await db.Lessons
                .Where(l => l.ModuleId == module15.Id)
                .Select(l => l.Slug)
                .ToListAsync()).ToHashSet();

            var allModule15Lessons = Module15ClassesPart1Seeder.GetLessons(module15.Id)
                .Concat(Module15ClassesPart2Seeder.GetLessons(module15.Id))
                .ToList();

            var missingM15Lessons = allModule15Lessons.Where(l => !existingM15Slugs.Contains(l.Slug)).ToList();
            if (missingM15Lessons.Count > 0)
            {
                db.Lessons.AddRange(missingM15Lessons);
                await db.SaveChangesAsync();
            }

            var seededM15Count = await db.Lessons.CountAsync(l => l.ModuleId == module15.Id);
            if (seededM15Count >= allModule15Lessons.Count && !module15.IsPublished)
            {
                module15.IsPublished = true;
                await db.SaveChangesAsync();
            }
        }

        // 18. Seed remaining sidebar lessons into existing modules (Id 12..19) + Data Structures & How To
        static async Task SeedMissingAsync(AppDbContext ctx, CourseModule mod, List<Lesson> lessons)
        {
            var existingSlugs = (await ctx.Lessons
                .Where(l => l.ModuleId == mod.Id)
                .Select(l => l.Slug)
                .ToListAsync()).ToHashSet();

            var missing = lessons.Where(l => !existingSlugs.Contains(l.Slug)).ToList();
            if (missing.Count > 0)
            {
                ctx.Lessons.AddRange(missing);
                await ctx.SaveChangesAsync();
            }

            var count = await ctx.Lessons.CountAsync(l => l.ModuleId == mod.Id);
            if (count >= lessons.Count && !mod.IsPublished)
            {
                mod.IsPublished = true;
                await ctx.SaveChangesAsync();
            }
        }

        var modAdv = await db.CourseModules.FirstOrDefaultAsync(m => m.Id == 12);
        if (modAdv is not null) await SeedMissingAsync(db, modAdv, RemainingSidebarErrorsAndAdvancedSeeder.GetAdvancedCSharpLessons(modAdv.Id));

        var modErr = await db.CourseModules.FirstOrDefaultAsync(m => m.Id == 13);
        if (modErr is not null) await SeedMissingAsync(db, modErr, RemainingSidebarErrorsAndAdvancedSeeder.GetExceptionHandlingLessons(modErr.Id));

        var modLinq = await db.CourseModules.FirstOrDefaultAsync(m => m.Id == 14);
        if (modLinq is not null) await SeedMissingAsync(db, modLinq, RemainingSidebarErrorsAndAdvancedSeeder.GetSingleLesson(modLinq.Id, "linq"));

        var modAsync = await db.CourseModules.FirstOrDefaultAsync(m => m.Id == 15);
        if (modAsync is not null) await SeedMissingAsync(db, modAsync, RemainingSidebarErrorsAndAdvancedSeeder.GetSingleLesson(modAsync.Id, "async"));

        var modFiles = await db.CourseModules.FirstOrDefaultAsync(m => m.Id == 16);
        if (modFiles is not null) await SeedMissingAsync(db, modFiles, RemainingSidebarErrorsAndAdvancedSeeder.GetSingleLesson(modFiles.Id, "files"));

        var modEf = await db.CourseModules.FirstOrDefaultAsync(m => m.Id == 17);
        if (modEf is not null) await SeedMissingAsync(db, modEf, RemainingSidebarErrorsAndAdvancedSeeder.GetSingleLesson(modEf.Id, "ef"));

        var modApi = await db.CourseModules.FirstOrDefaultAsync(m => m.Id == 18);
        if (modApi is not null) await SeedMissingAsync(db, modApi, RemainingSidebarErrorsAndAdvancedSeeder.GetSingleLesson(modApi.Id, "aspnet"));

        var modProj = await db.CourseModules.FirstOrDefaultAsync(m => m.Id == 19);
        if (modProj is not null) await SeedMissingAsync(db, modProj, RemainingSidebarErrorsAndAdvancedSeeder.GetSingleLesson(modProj.Id, "projects"));

        var modDs = await db.CourseModules.FirstOrDefaultAsync(m => m.Slug == "csharp-data-structures");
        if (modDs is null)
        {
            modDs = new CourseModule
            {
                ModuleCode = "24",
                Title = "C# Data Structures",
                Slug = "csharp-data-structures",
                Description = "Generic collections in depth: List<T>, Dictionary<K, V>, HashSet<T>, Queue<T>, aur Stack<T>.",
                IconClass = "bi-collection",
                DifficultyLevel = DifficultyLevel.Intermediate,
                OrderIndex = 24,
                EstimatedHours = 3,
                IsPublished = false
            };
            db.CourseModules.Add(modDs);
            await db.SaveChangesAsync();
        }
        await SeedMissingAsync(db, modDs, RemainingSidebarDataStructuresSeeder.GetLessons(modDs.Id));

        var modHowTo = await db.CourseModules.FirstOrDefaultAsync(m => m.Slug == "csharp-how-to");
        if (modHowTo is null)
        {
            modHowTo = new CourseModule
            {
                ModuleCode = "25",
                Title = "C# How To",
                Slug = "csharp-how-to",
                Description = "Quick practical recipes: Add Two Numbers, Reverse a String, Find Max & Min, Palindrome, Word Count aur Format Currency.",
                IconClass = "bi-lightbulb",
                DifficultyLevel = DifficultyLevel.Beginner,
                OrderIndex = 25,
                EstimatedHours = 2,
                IsPublished = false
            };
            db.CourseModules.Add(modHowTo);
            await db.SaveChangesAsync();
        }
        await SeedMissingAsync(db, modHowTo, RemainingSidebarHowToSeeder.GetLessons(modHowTo.Id));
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
