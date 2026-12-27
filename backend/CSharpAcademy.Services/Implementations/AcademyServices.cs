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
                IsPublished = m.IsPublished,
                LessonCount = m.Lessons.Count(l => l.IsPublished),
                Lessons = m.Lessons
                    .Where(l => l.IsPublished)
                    .OrderBy(l => l.OrderIndex)
                    .Select(l => new LessonSummaryDto
                    {
                        Id = l.Id,
                        ModuleId = l.ModuleId,
                        ModuleSlug = m.Slug,
                        Title = l.Title,
                        Slug = l.Slug,
                        OrderIndex = l.OrderIndex,
                        DifficultyLevel = l.DifficultyLevel.ToString(),
                        EstimatedMinutes = l.EstimatedMinutes,
                        ShortSummary = l.ShortSummary,
                        ExampleCount = l.Examples.Count,
                        ExerciseCount = l.Exercises.Count(e => e.IsActive),
                        QuizCount = l.QuizQuestions.Count(q => q.IsActive),
                        IsCompleted = completedIds.Contains(l.Id)
                    })
                    .ToList()
            })
            .ToListAsync(ct);

        return modules;
    }

    public async Task<CourseModuleDto?> GetModuleBySlugAsync(string slug, int userId, CancellationToken ct = default)
    {
        var completedIds = (await _db.UserProgress
            .AsNoTracking()
            .Where(p => p.UserId == userId && p.Status == ProgressStatus.Completed)
            .Select(p => p.LessonId)
            .ToListAsync(ct)).ToHashSet();

        return await _db.CourseModules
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
                IsPublished = m.IsPublished,
                LessonCount = m.Lessons.Count(l => l.IsPublished),
                Lessons = m.Lessons
                    .Where(l => l.IsPublished)
                    .OrderBy(l => l.OrderIndex)
                    .Select(l => new LessonSummaryDto
                    {
                        Id = l.Id,
                        ModuleId = l.ModuleId,
                        ModuleSlug = m.Slug,
                        Title = l.Title,
                        Slug = l.Slug,
                        OrderIndex = l.OrderIndex,
                        DifficultyLevel = l.DifficultyLevel.ToString(),
                        EstimatedMinutes = l.EstimatedMinutes,
                        ShortSummary = l.ShortSummary,
                        ExampleCount = l.Examples.Count,
                        ExerciseCount = l.Exercises.Count(e => e.IsActive),
                        QuizCount = l.QuizQuestions.Count(q => q.IsActive),
                        IsCompleted = completedIds.Contains(l.Id)
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);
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

        return await _db.Lessons
            .AsNoTracking()
            .Where(l => l.IsPublished && l.Module.Slug == moduleSlug)
            .OrderBy(l => l.OrderIndex)
            .Select(l => new LessonSummaryDto
            {
                Id = l.Id,
                ModuleId = l.ModuleId,
                ModuleSlug = l.Module.Slug,
                Title = l.Title,
                Slug = l.Slug,
                OrderIndex = l.OrderIndex,
                DifficultyLevel = l.DifficultyLevel.ToString(),
                EstimatedMinutes = l.EstimatedMinutes,
                ShortSummary = l.ShortSummary,
                ExampleCount = l.Examples.Count,
                ExerciseCount = l.Exercises.Count(e => e.IsActive),
                QuizCount = l.QuizQuestions.Count(q => q.IsActive),
                IsCompleted = completedIds.Contains(l.Id)
            })
            .ToListAsync(ct);
    }

    public async Task<LessonDetailDto?> GetLessonBySlugAsync(string slug, CancellationToken ct = default)
    {
        var lesson = await _db.Lessons
            .AsNoTracking()
            .Include(l => l.Module)
            .Include(l => l.Examples.OrderBy(e => e.OrderIndex))
            .Include(l => l.Exercises.Where(e => e.IsActive).OrderBy(e => e.OrderIndex))
            .Include(l => l.QuizQuestions.Where(q => q.IsActive))
            .FirstOrDefaultAsync(l => l.Slug == slug && l.IsPublished, ct);

        if (lesson is null) return null;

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
            Examples = lesson.Examples.Select(e => new LessonExampleDto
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
            }).ToList(),
            Exercises = lesson.Exercises.Select(e => new PracticeExerciseDto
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
            }).ToList(),
            QuizCount = lesson.QuizQuestions.Count,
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

        return await _db.Lessons
            .AsNoTracking()
            .Where(l => l.IsPublished && (l.Title.ToLower().Contains(term) || l.ShortSummary.ToLower().Contains(term)))
            .OrderBy(l => l.OrderIndex)
            .Select(l => new LessonSummaryDto
            {
                Id = l.Id,
                ModuleId = l.ModuleId,
                ModuleSlug = l.Module.Slug,
                Title = l.Title,
                Slug = l.Slug,
                OrderIndex = l.OrderIndex,
                DifficultyLevel = l.DifficultyLevel.ToString(),
                EstimatedMinutes = l.EstimatedMinutes,
                ShortSummary = l.ShortSummary,
                ExampleCount = l.Examples.Count,
                ExerciseCount = l.Exercises.Count(e => e.IsActive),
                QuizCount = l.QuizQuestions.Count(q => q.IsActive),
                IsCompleted = completedIds.Contains(l.Id)
            })
            .ToListAsync(ct);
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
        return await _db.QuizQuestions
            .AsNoTracking()
            .Where(q => q.LessonId == lessonId && q.IsActive)
            .OrderBy(q => q.OrderIndex)
            .Select(q => new QuizQuestionDto
            {
                Id = q.Id,
                LessonId = q.LessonId,
                QuestionText = q.QuestionText,
                CodeSnippet = q.CodeSnippet,
                Points = q.Points,
                OrderIndex = q.OrderIndex,
                Options = q.Options.OrderBy(o => o.OrderIndex).Select(o => new QuizOptionDto
                {
                    Id = o.Id,
                    OptionText = o.OptionText,
                    OrderIndex = o.OrderIndex
                }).ToList()
            })
            .ToListAsync(ct);
    }

    public async Task<QuizSubmitResultDto?> SubmitQuizAsync(QuizSubmitRequestDto request, int userId, CancellationToken ct = default)
    {
        var questions = await _db.QuizQuestions
            .AsNoTracking()
            .Include(q => q.Options)
            .Where(q => q.LessonId == request.LessonId && q.IsActive)
            .OrderBy(q => q.OrderIndex)
            .ToListAsync(ct);

        if (questions.Count == 0) return null;

        var answerMap = request.Answers
            .GroupBy(a => a.QuestionId)
            .ToDictionary(g => g.Key, g => g.First().SelectedOptionId);

        var results = new List<QuizQuestionResultDto>();
        int correctCount = 0;

        foreach (var q in questions)
        {
            var correctOption = q.Options.FirstOrDefault(o => o.IsCorrect);
            answerMap.TryGetValue(q.Id, out int selectedId);
            bool isCorrect = correctOption is not null && selectedId == correctOption.Id;
            if (isCorrect) correctCount++;

            results.Add(new QuizQuestionResultDto
            {
                QuestionId = q.Id,
                IsCorrect = isCorrect,
                SelectedOptionId = selectedId,
                CorrectOptionId = correctOption?.Id ?? 0,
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
        var records = await _db.UserProgress
            .AsNoTracking()
            .Include(p => p.Lesson)
                .ThenInclude(l => l.Module)
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.UpdatedAt)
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
                LessonTitle = r.Lesson.Title,
                LessonSlug = r.Lesson.Slug,
                ModuleTitle = r.Lesson.Module.Title,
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
            .Include(l => l.Module)
            .FirstOrDefaultAsync(l => l.Id == request.LessonId, ct);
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
            ModuleTitle = lesson.Module.Title,
            Status = record.Status.ToString(),
            TimeSpentMinutes = record.TimeSpentMinutes,
            CompletedAt = record.CompletedAt
        };
    }
}
