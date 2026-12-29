using System.Text.Json;
using CSharpAcademy.Data;
using CSharpAcademy.Models.DTOs;
using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using CSharpAcademy.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CSharpAcademy.Services.Implementations;

public class ModuleService : IModuleService
{
    private readonly AppDbContext _db;
    public ModuleService(AppDbContext db) => _db = db;

    public async Task<List<CourseModuleDto>> GetAllModulesAsync(int userId, CancellationToken ct = default)
    {
        // Flat scalar queries to avoid SQL Server Express RESOURCE_SEMAPHORE waits from nested subqueries.
        var completedIds = (await _db.UserProgress
            .AsNoTracking()
            .Where(p => p.UserId == userId && p.Status == ProgressStatus.Completed)
            .Select(p => p.LessonId)
            .ToListAsync(ct)).ToHashSet();

        var modules = await _db.CourseModules
            .AsNoTracking()
            .OrderBy(m => m.OrderIndex)
            .Select(m => new CourseModuleDto
            {
                Id = m.Id,
                Title = m.Title,
                Slug = m.Slug,
                ModuleCode = m.ModuleCode,
                Description = m.Description,
                IconClass = m.IconClass,
                DifficultyLevel = m.DifficultyLevel.ToString(),
                OrderIndex = m.OrderIndex,
                EstimatedHours = m.EstimatedHours,
                IsPublished = m.IsPublished
            })
            .ToListAsync(ct);

        var moduleSlugs = modules.ToDictionary(m => m.Id, m => m.Slug);

        var lessons = await _db.Lessons
            .AsNoTracking()
            .Where(l => l.IsPublished)
            .Select(l => new
            {
                l.Id,
                l.ModuleId,
                l.Title,
                l.Slug,
                l.OrderIndex,
                l.DifficultyLevel,
                l.EstimatedMinutes,
                l.ShortSummary
            })
            .ToListAsync(ct);

        var exampleCounts = await _db.LessonExamples
            .AsNoTracking()
            .GroupBy(e => e.LessonId)
            .Select(g => new { LessonId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.LessonId, x => x.Count, ct);

        var exerciseCounts = await _db.PracticeExercises
            .AsNoTracking()
            .Where(e => e.IsActive)
            .GroupBy(e => e.LessonId)
            .Select(g => new { LessonId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.LessonId, x => x.Count, ct);

        var quizCounts = await _db.QuizQuestions
            .AsNoTracking()
            .Where(q => q.IsActive)
            .GroupBy(q => q.LessonId)
            .Select(g => new { LessonId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.LessonId, x => x.Count, ct);

        var lessonsByModule = lessons
            .GroupBy(l => l.ModuleId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(l => l.OrderIndex)
                    .Select(l => new LessonSummaryDto
                    {
                        Id = l.Id,
                        ModuleId = l.ModuleId,
                        ModuleSlug = moduleSlugs.GetValueOrDefault(l.ModuleId, string.Empty),
                        Title = l.Title,
                        Slug = l.Slug,
                        OrderIndex = l.OrderIndex,
                        DifficultyLevel = l.DifficultyLevel.ToString(),
                        EstimatedMinutes = l.EstimatedMinutes,
                        ShortSummary = l.ShortSummary,
                        ExampleCount = exampleCounts.GetValueOrDefault(l.Id),
                        ExerciseCount = exerciseCounts.GetValueOrDefault(l.Id),
                        QuizCount = quizCounts.GetValueOrDefault(l.Id),
                        IsCompleted = completedIds.Contains(l.Id)
                    })
                    .ToList());

        foreach (var mod in modules)
        {
            var modLessons = lessonsByModule.GetValueOrDefault(mod.Id) ?? new List<LessonSummaryDto>();
            mod.Lessons = modLessons;
            mod.LessonCount = modLessons.Count;
        }

        return modules;
    }

    public async Task<CourseModuleDto?> GetModuleBySlugAsync(string slug, int userId, CancellationToken ct = default)
    {
        var mod = await _db.CourseModules
            .AsNoTracking()
            .Where(m => m.Slug == slug)
            .Select(m => new CourseModuleDto
            {
                Id = m.Id,
                Title = m.Title,
                Slug = m.Slug,
                ModuleCode = m.ModuleCode,
                Description = m.Description,
                IconClass = m.IconClass,
                DifficultyLevel = m.DifficultyLevel.ToString(),
                OrderIndex = m.OrderIndex,
                EstimatedHours = m.EstimatedHours,
                IsPublished = m.IsPublished
            })
            .FirstOrDefaultAsync(ct);

        if (mod is null) return null;

        var completedIds = (await _db.UserProgress
            .AsNoTracking()
            .Where(p => p.UserId == userId && p.Status == ProgressStatus.Completed)
            .Select(p => p.LessonId)
            .ToListAsync(ct)).ToHashSet();

        var lessons = await _db.Lessons
            .AsNoTracking()
            .Where(l => l.ModuleId == mod.Id && l.IsPublished)
            .OrderBy(l => l.OrderIndex)
            .Select(l => new
            {
                l.Id,
                l.ModuleId,
                l.Title,
                l.Slug,
                l.OrderIndex,
                l.DifficultyLevel,
                l.EstimatedMinutes,
                l.ShortSummary
            })
            .ToListAsync(ct);

        var lessonIds = lessons.Select(l => l.Id).ToList();

        var exampleCounts = lessonIds.Count == 0
            ? new Dictionary<int, int>()
            : await _db.LessonExamples.AsNoTracking()
                .Where(e => lessonIds.Contains(e.LessonId))
                .GroupBy(e => e.LessonId)
                .Select(g => new { LessonId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.LessonId, x => x.Count, ct);

        var exerciseCounts = lessonIds.Count == 0
            ? new Dictionary<int, int>()
            : await _db.PracticeExercises.AsNoTracking()
                .Where(e => e.IsActive && lessonIds.Contains(e.LessonId))
                .GroupBy(e => e.LessonId)
                .Select(g => new { LessonId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.LessonId, x => x.Count, ct);

        var quizCounts = lessonIds.Count == 0
            ? new Dictionary<int, int>()
            : await _db.QuizQuestions.AsNoTracking()
                .Where(q => q.IsActive && lessonIds.Contains(q.LessonId))
                .GroupBy(q => q.LessonId)
                .Select(g => new { LessonId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.LessonId, x => x.Count, ct);

        mod.Lessons = lessons.Select(l => new LessonSummaryDto
        {
            Id = l.Id,
            ModuleId = l.ModuleId,
            ModuleSlug = mod.Slug,
            Title = l.Title,
            Slug = l.Slug,
            OrderIndex = l.OrderIndex,
            DifficultyLevel = l.DifficultyLevel.ToString(),
            EstimatedMinutes = l.EstimatedMinutes,
            ShortSummary = l.ShortSummary,
            ExampleCount = exampleCounts.GetValueOrDefault(l.Id),
            ExerciseCount = exerciseCounts.GetValueOrDefault(l.Id),
            QuizCount = quizCounts.GetValueOrDefault(l.Id),
            IsCompleted = completedIds.Contains(l.Id)
        }).ToList();
        mod.LessonCount = mod.Lessons.Count;

        return mod;
    }
}

public class LessonService : ILessonService
{
    private readonly AppDbContext _db;
    public LessonService(AppDbContext db) => _db = db;

    public async Task<List<LessonSummaryDto>> GetLessonsByModuleSlugAsync(string moduleSlug, int userId, CancellationToken ct = default)
    {
        var completedIds = (await _db.UserProgress
            .AsNoTracking()
            .Where(p => p.UserId == userId && p.Status == ProgressStatus.Completed)
            .Select(p => p.LessonId)
            .ToListAsync(ct)).ToHashSet();

        var lessons = await _db.Lessons
            .AsNoTracking()
            .Where(l => l.IsPublished && l.Module.Slug == moduleSlug)
            .OrderBy(l => l.OrderIndex)
            .Select(l => new
            {
                l.Id,
                l.ModuleId,
                ModuleSlug = l.Module.Slug,
                l.Title,
                l.Slug,
                l.OrderIndex,
                l.DifficultyLevel,
                l.EstimatedMinutes,
                l.ShortSummary
            })
            .ToListAsync(ct);

        if (lessons.Count == 0) return new List<LessonSummaryDto>();

        var lessonIds = lessons.Select(l => l.Id).ToList();
        var exampleCounts = await _db.LessonExamples.AsNoTracking()
            .Where(e => lessonIds.Contains(e.LessonId))
            .GroupBy(e => e.LessonId)
            .Select(g => new { LessonId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.LessonId, x => x.Count, ct);
        var exerciseCounts = await _db.PracticeExercises.AsNoTracking()
            .Where(e => e.IsActive && lessonIds.Contains(e.LessonId))
            .GroupBy(e => e.LessonId)
            .Select(g => new { LessonId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.LessonId, x => x.Count, ct);
        var quizCounts = await _db.QuizQuestions.AsNoTracking()
            .Where(q => q.IsActive && lessonIds.Contains(q.LessonId))
            .GroupBy(q => q.LessonId)
            .Select(g => new { LessonId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.LessonId, x => x.Count, ct);

        return lessons.Select(l => new LessonSummaryDto
        {
            Id = l.Id,
            ModuleId = l.ModuleId,
            ModuleSlug = l.ModuleSlug,
            Title = l.Title,
            Slug = l.Slug,
            OrderIndex = l.OrderIndex,
            DifficultyLevel = l.DifficultyLevel.ToString(),
            EstimatedMinutes = l.EstimatedMinutes,
            ShortSummary = l.ShortSummary,
            ExampleCount = exampleCounts.GetValueOrDefault(l.Id),
            ExerciseCount = exerciseCounts.GetValueOrDefault(l.Id),
            QuizCount = quizCounts.GetValueOrDefault(l.Id),
            IsCompleted = completedIds.Contains(l.Id)
        }).ToList();
    }

    public async Task<LessonDetailDto?> GetLessonBySlugAsync(string slug, CancellationToken ct = default)
    {
        // Execute compact flat queries instead of a multi-collection JOIN with NVARCHAR(MAX) sorts
        // to avoid large SQL Server Express memory grants (RESOURCE_SEMAPHORE waits).
        var lesson = await _db.Lessons
            .AsNoTracking()
            .Include(l => l.Module)
            .FirstOrDefaultAsync(l => l.Slug == slug && l.IsPublished, ct);

        if (lesson is null) return null;

        var examples = await _db.LessonExamples
            .AsNoTracking()
            .Where(e => e.LessonId == lesson.Id)
            .OrderBy(e => e.OrderIndex)
            .Select(e => new LessonExampleDto
            {
                Id = e.Id,
                LessonId = e.LessonId,
                Title = e.Title,
                Category = e.Category,
                DescriptionHinglish = e.DescriptionHinglish,
                Code = e.Code,
                ExpectedOutput = e.ExpectedOutput,
                IsProductionStyle = e.IsProductionStyle,
                OrderIndex = e.OrderIndex
            })
            .ToListAsync(ct);

        var exercises = await _db.PracticeExercises
            .AsNoTracking()
            .Where(e => e.LessonId == lesson.Id && e.IsActive)
            .OrderBy(e => e.OrderIndex)
            .Select(e => new PracticeExerciseDto
            {
                Id = e.Id,
                LessonId = e.LessonId,
                LessonTitle = lesson.Title,
                LessonSlug = lesson.Slug,
                Title = e.Title,
                ProblemStatementHinglish = e.ProblemStatementHinglish,
                StarterCode = e.StarterCode,
                ExpectedOutput = e.ExpectedOutput,
                HintHinglish = e.HintHinglish,
                DifficultyLevel = e.DifficultyLevel.ToString(),
                Points = e.Points,
                OrderIndex = e.OrderIndex
            })
            .ToListAsync(ct);

        int quizCount = await _db.QuizQuestions
            .AsNoTracking()
            .CountAsync(q => q.LessonId == lesson.Id && q.IsActive, ct);

        var siblingNav = await _db.Lessons
            .AsNoTracking()
            .Where(l => l.ModuleId == lesson.ModuleId && l.IsPublished)
            .OrderBy(l => l.OrderIndex)
            .Select(l => new LessonNavLinkDto { Title = l.Title, Slug = l.Slug, OrderIndex = l.OrderIndex })
            .ToListAsync(ct);

        int idx = siblingNav.FindIndex(s => s.Slug == lesson.Slug);

        return new LessonDetailDto
        {
            Id = lesson.Id,
            ModuleId = lesson.ModuleId,
            ModuleTitle = lesson.Module.Title,
            ModuleSlug = lesson.Module.Slug,
            Title = lesson.Title,
            Slug = lesson.Slug,
            OrderIndex = lesson.OrderIndex,
            DifficultyLevel = lesson.DifficultyLevel.ToString(),
            EstimatedMinutes = lesson.EstimatedMinutes,
            ShortSummary = lesson.ShortSummary,
            LearningObjectives = ParseJson<List<string>>(lesson.LearningObjectivesJson, new()),
            WhatIsConcept = lesson.WhatIsConcept,
            WhyWeNeedIt = lesson.WhyWeNeedIt,
            HinglishExplanation = lesson.HinglishExplanation,
            EnglishTechnicalDefinition = lesson.EnglishTechnicalDefinition,
            SyntaxCode = lesson.SyntaxCode,
            BasicExampleCode = lesson.BasicExampleCode,
            LineByLineExplanation = ParseJson<List<LineExplanationDto>>(lesson.LineByLineExplanationJson, new()),
            ExpectedOutput = lesson.ExpectedOutput,
            HowItWorksInternally = lesson.HowItWorksInternally,
            AspNetCoreUsage = lesson.AspNetCoreUsage,
            AspNetCoreCodeExample = lesson.AspNetCoreCodeExample,
            CommonMistakes = ParseJson<List<CommonMistakeDto>>(lesson.CommonMistakesJson, new()),
            BestPractices = ParseJson<List<string>>(lesson.BestPracticesJson, new()),
            QuickNotes = ParseJson<List<string>>(lesson.QuickNotesJson, new()),
            Summary = lesson.Summary,
            StarterPlaygroundCode = lesson.StarterPlaygroundCode,
            Examples = examples,
            Exercises = exercises,
            QuizCount = quizCount,
            PreviousLesson = idx > 0 ? siblingNav[idx - 1] : null,
            NextLesson = idx >= 0 && idx < siblingNav.Count - 1 ? siblingNav[idx + 1] : null
        };
    }

    public async Task<List<LessonExampleDto>> GetLessonExamplesAsync(int lessonId, CancellationToken ct = default)
    {
        return await _db.LessonExamples
            .AsNoTracking()
            .Where(e => e.LessonId == lessonId)
            .OrderBy(e => e.OrderIndex)
            .Select(e => new LessonExampleDto
            {
                Id = e.Id,
                LessonId = e.LessonId,
                Title = e.Title,
                Category = e.Category,
                DescriptionHinglish = e.DescriptionHinglish,
                Code = e.Code,
                ExpectedOutput = e.ExpectedOutput,
                IsProductionStyle = e.IsProductionStyle,
                OrderIndex = e.OrderIndex
            })
            .ToListAsync(ct);
    }

    public async Task<List<LessonSummaryDto>> SearchLessonsAsync(string query, int userId, CancellationToken ct = default)
    {
        var term = query.Trim().ToLower();
        if (string.IsNullOrEmpty(term)) return new();

        var completedIds = (await _db.UserProgress
            .AsNoTracking()
            .Where(p => p.UserId == userId && p.Status == ProgressStatus.Completed)
            .Select(p => p.LessonId)
            .ToListAsync(ct)).ToHashSet();

        var lessons = await _db.Lessons
            .AsNoTracking()
            .Where(l => l.IsPublished && (l.Title.ToLower().Contains(term) || l.ShortSummary.ToLower().Contains(term)))
            .OrderBy(l => l.OrderIndex)
            .Select(l => new
            {
                l.Id,
                l.ModuleId,
                ModuleSlug = l.Module.Slug,
                l.Title,
                l.Slug,
                l.OrderIndex,
                l.DifficultyLevel,
                l.EstimatedMinutes,
                l.ShortSummary
            })
            .ToListAsync(ct);

        if (lessons.Count == 0) return new List<LessonSummaryDto>();

        var lessonIds = lessons.Select(l => l.Id).ToList();
        var exampleCounts = await _db.LessonExamples.AsNoTracking()
            .Where(e => lessonIds.Contains(e.LessonId))
            .GroupBy(e => e.LessonId)
            .Select(g => new { LessonId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.LessonId, x => x.Count, ct);
        var exerciseCounts = await _db.PracticeExercises.AsNoTracking()
            .Where(e => e.IsActive && lessonIds.Contains(e.LessonId))
            .GroupBy(e => e.LessonId)
            .Select(g => new { LessonId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.LessonId, x => x.Count, ct);
        var quizCounts = await _db.QuizQuestions.AsNoTracking()
            .Where(q => q.IsActive && lessonIds.Contains(q.LessonId))
            .GroupBy(q => q.LessonId)
            .Select(g => new { LessonId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.LessonId, x => x.Count, ct);

        return lessons.Select(l => new LessonSummaryDto
        {
            Id = l.Id,
            ModuleId = l.ModuleId,
            ModuleSlug = l.ModuleSlug,
            Title = l.Title,
            Slug = l.Slug,
            OrderIndex = l.OrderIndex,
            DifficultyLevel = l.DifficultyLevel.ToString(),
            EstimatedMinutes = l.EstimatedMinutes,
            ShortSummary = l.ShortSummary,
            ExampleCount = exampleCounts.GetValueOrDefault(l.Id),
            ExerciseCount = exerciseCounts.GetValueOrDefault(l.Id),
            QuizCount = quizCounts.GetValueOrDefault(l.Id),
            IsCompleted = completedIds.Contains(l.Id)
        }).ToList();
    }

    private static T ParseJson<T>(string json, T fallback)
    {
        try { return JsonSerializer.Deserialize<T>(json) ?? fallback; }
        catch { return fallback; }
    }
}

public class ExerciseService : IExerciseService
{
    private readonly AppDbContext _db;
    private readonly ICodeExecutionService _executor;

    public ExerciseService(AppDbContext db, ICodeExecutionService executor)
    {
        _db = db;
        _executor = executor;
    }

    public async Task<List<PracticeExerciseDto>> GetAllExercisesAsync(CancellationToken ct = default)
    {
        return await _db.PracticeExercises
            .AsNoTracking()
            .Where(e => e.IsActive && e.Lesson.IsPublished)
            .OrderBy(e => e.Lesson.OrderIndex)
            .ThenBy(e => e.OrderIndex)
            .Select(e => new PracticeExerciseDto
            {
                Id = e.Id,
                LessonId = e.LessonId,
                LessonTitle = e.Lesson.Title,
                LessonSlug = e.Lesson.Slug,
                Title = e.Title,
                ProblemStatementHinglish = e.ProblemStatementHinglish,
                StarterCode = e.StarterCode,
                ExpectedOutput = e.ExpectedOutput,
                HintHinglish = e.HintHinglish,
                DifficultyLevel = e.DifficultyLevel.ToString(),
                Points = e.Points,
                OrderIndex = e.OrderIndex
            })
            .ToListAsync(ct);
    }

    public async Task<List<PracticeExerciseDto>> GetExercisesByLessonIdAsync(int lessonId, CancellationToken ct = default)
    {
        return await _db.PracticeExercises
            .AsNoTracking()
            .Where(e => e.IsActive && e.LessonId == lessonId)
            .OrderBy(e => e.OrderIndex)
            .Select(e => new PracticeExerciseDto
            {
                Id = e.Id,
                LessonId = e.LessonId,
                LessonTitle = e.Lesson.Title,
                LessonSlug = e.Lesson.Slug,
                Title = e.Title,
                ProblemStatementHinglish = e.ProblemStatementHinglish,
                StarterCode = e.StarterCode,
                ExpectedOutput = e.ExpectedOutput,
                HintHinglish = e.HintHinglish,
                DifficultyLevel = e.DifficultyLevel.ToString(),
                Points = e.Points,
                OrderIndex = e.OrderIndex
            })
            .ToListAsync(ct);
    }

    public async Task<ExerciseSubmitResultDto?> SubmitExerciseAsync(int exerciseId, ExerciseSubmitRequestDto request, int? userId, string clientIp, CancellationToken ct = default)
    {
        var exercise = await _db.PracticeExercises
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == exerciseId && e.IsActive, ct);

        if (exercise is null) return null;

        var execution = await _executor.ExecuteAsync(new CodeExecutionRequestDto
        {
            SourceCode = request.SourceCode,
            StandardInput = request.StandardInput,
            LessonId = exercise.LessonId
        }, userId, clientIp, exerciseId, ct);

        string expected = NormalizeOutput(exercise.ExpectedOutput);
        string actual = NormalizeOutput(execution.StandardOutput);
        bool passed = execution.IsSuccess && string.Equals(expected, actual, StringComparison.Ordinal);

        string feedback;
        if (execution.Status == ExecutionStatus.RunnerUnavailable.ToString())
            feedback = "Isolated C# Runner service abhi unreachable hai — exercise check karne ke liye Docker/Runner service start karein.";
        else if (!execution.IsSuccess)
            feedback = execution.FriendlyHintHinglish ?? "Code mein compile ya runtime error hai. Error panel check karke fix karein!";
        else if (passed)
            feedback = $"Shabaash! Output exact match hua! +{exercise.Points} points earned.";
        else
            feedback = "Code run hua, par output expected output se match nahi hua. Spacing, newlines aur capitalization check karein.";

        return new ExerciseSubmitResultDto
        {
            ExerciseId = exercise.Id,
            Passed = passed,
            FeedbackHinglish = feedback,
            ExpectedOutput = exercise.ExpectedOutput,
            ActualOutput = execution.StandardOutput.TrimEnd(),
            Execution = execution,
            PointsEarned = passed ? exercise.Points : 0
        };
    }

    private static string NormalizeOutput(string value) =>
        value.Replace("\r\n", "\n").Trim();
}

public class QuizService : IQuizService
{
    private readonly AppDbContext _db;
    public QuizService(AppDbContext db) => _db = db;

    public async Task<List<QuizQuestionDto>> GetQuizByLessonIdAsync(int lessonId, CancellationToken ct = default)
    {
        // Flat queries prevent SQL Server Express RESOURCE_SEMAPHORE waits on NVARCHAR(MAX) JOIN+SORT.
        var questions = await _db.QuizQuestions
            .AsNoTracking()
            .Where(q => q.LessonId == lessonId && q.IsActive)
            .Select(q => new QuizQuestionDto
            {
                Id = q.Id,
                LessonId = q.LessonId,
                QuestionText = q.QuestionText,
                CodeSnippet = q.CodeSnippet,
                Points = q.Points,
                OrderIndex = q.OrderIndex
            })
            .ToListAsync(ct);

        if (questions.Count == 0) return questions;

        var questionIds = questions.Select(q => q.Id).ToList();
        var options = await _db.QuizOptions
            .AsNoTracking()
            .Where(o => questionIds.Contains(o.QuizQuestionId))
            .Select(o => new
            {
                o.QuizQuestionId,
                o.Id,
                o.OptionText,
                o.OrderIndex
            })
            .ToListAsync(ct);

        var optionsByQ = options
            .GroupBy(o => o.QuizQuestionId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(o => o.OrderIndex)
                    .Select(o => new QuizOptionDto
                    {
                        Id = o.Id,
                        OptionText = o.OptionText,
                        OrderIndex = o.OrderIndex
                    })
                    .ToList());

        foreach (var q in questions)
        {
            q.Options = optionsByQ.GetValueOrDefault(q.Id) ?? new List<QuizOptionDto>();
        }

        return questions.OrderBy(q => q.OrderIndex).ToList();
    }

    public async Task<QuizSubmitResultDto?> SubmitQuizAsync(QuizSubmitRequestDto request, int userId, CancellationToken ct = default)
    {
        var questions = await _db.QuizQuestions
            .AsNoTracking()
            .Where(q => q.LessonId == request.LessonId && q.IsActive)
            .Select(q => new
            {
                q.Id,
                q.OrderIndex,
                q.ExplanationHinglish
            })
            .ToListAsync(ct);

        if (questions.Count == 0) return null;

        var questionIds = questions.Select(q => q.Id).ToList();
        var correctOptionByQuestion = await _db.QuizOptions
            .AsNoTracking()
            .Where(o => questionIds.Contains(o.QuizQuestionId) && o.IsCorrect)
            .Select(o => new { o.QuizQuestionId, o.Id })
            .ToDictionaryAsync(x => x.QuizQuestionId, x => x.Id, ct);

        var answerMap = request.Answers
            .GroupBy(a => a.QuestionId)
            .ToDictionary(g => g.Key, g => g.First().SelectedOptionId);

        var results = new List<QuizQuestionResultDto>();
        int correctCount = 0;

        foreach (var q in questions.OrderBy(q => q.OrderIndex))
        {
            correctOptionByQuestion.TryGetValue(q.Id, out int correctOptionId);
            answerMap.TryGetValue(q.Id, out int selectedId);
            bool isCorrect = correctOptionId != 0 && selectedId == correctOptionId;
            if (isCorrect) correctCount++;

            results.Add(new QuizQuestionResultDto
            {
                QuestionId = q.Id,
                IsCorrect = isCorrect,
                SelectedOptionId = selectedId,
                CorrectOptionId = correctOptionId,
                ExplanationHinglish = q.ExplanationHinglish
            });
        }

        int pct = (int)Math.Round(correctCount * 100.0 / questions.Count);
        bool passed = pct >= 60;

        _db.UserQuizAttempts.Add(new UserQuizAttempt
        {
            UserId = userId,
            LessonId = request.LessonId,
            TotalQuestions = questions.Count,
            CorrectAnswers = correctCount,
            ScorePercentage = pct,
            AnswersJson = JsonSerializer.Serialize(request.Answers),
            AttemptedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);

        return new QuizSubmitResultDto
        {
            LessonId = request.LessonId,
            TotalQuestions = questions.Count,
            CorrectAnswers = correctCount,
            ScorePercentage = pct,
            Passed = passed,
            MessageHinglish = passed
                ? $"Badhiya! Aapne {correctCount}/{questions.Count} ({pct}%) sahi answers diye."
                : $"Aapka score {correctCount}/{questions.Count} ({pct}%) raha. Hinglish explanations padhkar ek baar phir try karein!",
            QuestionResults = results
        };
    }
}

public class ProgressService : IProgressService
{
    private readonly AppDbContext _db;
    public ProgressService(AppDbContext db) => _db = db;

    public async Task<int> GetDefaultUserIdAsync(CancellationToken ct = default)
    {
        var user = await _db.Users.AsNoTracking().OrderBy(u => u.Id).FirstOrDefaultAsync(ct);
        return user?.Id ?? 0;
    }

    public async Task<OverallProgressDto> GetOverallProgressAsync(int userId, CancellationToken ct = default)
    {
        int totalLessons = await _db.Lessons.AsNoTracking().CountAsync(l => l.IsPublished, ct);

        // Project only scalar columns instead of Include(Lesson) to avoid reading all NVARCHAR(MAX) lesson bodies.
        var records = await _db.UserProgress
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.UpdatedAt)
            .Select(p => new
            {
                p.LessonId,
                LessonTitle = p.Lesson.Title,
                LessonSlug = p.Lesson.Slug,
                ModuleTitle = p.Lesson.Module.Title,
                p.Status,
                p.TimeSpentMinutes,
                p.CompletedAt
            })
            .ToListAsync(ct);

        int completed = records.Count(r => r.Status == ProgressStatus.Completed);
        int inProgress = records.Count(r => r.Status == ProgressStatus.InProgress);
        int totalTime = records.Sum(r => r.TimeSpentMinutes);

        var attempts = await _db.UserQuizAttempts
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .Select(a => a.ScorePercentage)
            .ToListAsync(ct);

        int executions = await _db.CodeSubmissions
            .AsNoTracking()
            .CountAsync(s => s.UserId == userId, ct);

        return new OverallProgressDto
        {
            TotalPublishedLessons = totalLessons,
            CompletedLessons = completed,
            InProgressLessons = inProgress,
            CompletionPercentage = totalLessons == 0 ? 0 : (int)Math.Round(completed * 100.0 / totalLessons),
            TotalTimeSpentMinutes = totalTime,
            QuizAttemptsCount = attempts.Count,
            AverageQuizScore = attempts.Count == 0 ? 0 : (int)Math.Round(attempts.Average()),
            CodeExecutionsCount = executions,
            Lessons = records.Select(r => new LessonProgressDto
            {
                LessonId = r.LessonId,
                LessonTitle = r.LessonTitle,
                LessonSlug = r.LessonSlug,
                ModuleTitle = r.ModuleTitle,
                Status = r.Status.ToString(),
                TimeSpentMinutes = r.TimeSpentMinutes,
                CompletedAt = r.CompletedAt
            }).ToList()
        };
    }

    public async Task<LessonProgressDto?> UpsertProgressAsync(int userId, ProgressUpdateRequestDto request, CancellationToken ct = default)
    {
        var lesson = await _db.Lessons
            .AsNoTracking()
            .Where(l => l.Id == request.LessonId)
            .Select(l => new
            {
                l.Id,
                l.Title,
                l.Slug,
                ModuleTitle = l.Module.Title
            })
            .FirstOrDefaultAsync(ct);
        if (lesson is null) return null;

        var record = await _db.UserProgress
            .FirstOrDefaultAsync(p => p.UserId == userId && p.LessonId == request.LessonId, ct);

        if (record is null)
        {
            record = new UserProgress
            {
                UserId = userId,
                LessonId = request.LessonId,
                Status = request.Status,
                TimeSpentMinutes = request.TimeSpentMinutes,
                CompletedAt = request.Status == ProgressStatus.Completed ? DateTime.UtcNow : null
            };
            _db.UserProgress.Add(record);
        }
        else
        {
            record.Status = request.Status;
            record.TimeSpentMinutes = Math.Max(record.TimeSpentMinutes, request.TimeSpentMinutes);
            if (request.Status == ProgressStatus.Completed && record.CompletedAt is null)
                record.CompletedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(ct);

        return new LessonProgressDto
        {
            LessonId = lesson.Id,
            LessonTitle = lesson.Title,
            LessonSlug = lesson.Slug,
            ModuleTitle = lesson.ModuleTitle,
            Status = record.Status.ToString(),
            TimeSpentMinutes = record.TimeSpentMinutes,
            CompletedAt = record.CompletedAt
        };
    }
}
