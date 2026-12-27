using CSharpAcademy.Models.Enums;

namespace CSharpAcademy.Models.Entities;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class CourseModule : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ModuleCode { get; set; } = string.Empty; // e.g., "01"
    public string Description { get; set; } = string.Empty;
    public string IconClass { get; set; } = "bi-code-square";
    public DifficultyLevel DifficultyLevel { get; set; } = DifficultyLevel.Beginner;
    public int OrderIndex { get; set; }
    public int EstimatedHours { get; set; } = 2;
    public bool IsPublished { get; set; } = false;

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}

public class Lesson : BaseEntity
{
    public int ModuleId { get; set; }
    public CourseModule Module { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
    public DifficultyLevel DifficultyLevel { get; set; } = DifficultyLevel.Beginner;
    public int EstimatedMinutes { get; set; } = 15;
    public string ShortSummary { get; set; } = string.Empty;

    // Standardized 19-section Hinglish + English teaching format
    public string LearningObjectivesJson { get; set; } = "[]";
    public string WhatIsConcept { get; set; } = string.Empty;
    public string WhyWeNeedIt { get; set; } = string.Empty;
    public string HinglishExplanation { get; set; } = string.Empty;
    public string EnglishTechnicalDefinition { get; set; } = string.Empty;
    public string SyntaxCode { get; set; } = string.Empty;
    public string BasicExampleCode { get; set; } = string.Empty;
    public string LineByLineExplanationJson { get; set; } = "[]";
    public string ExpectedOutput { get; set; } = string.Empty;
    public string HowItWorksInternally { get; set; } = string.Empty;
    public string AspNetCoreUsage { get; set; } = string.Empty;
    public string AspNetCoreCodeExample { get; set; } = string.Empty;
    public string CommonMistakesJson { get; set; } = "[]";
    public string BestPracticesJson { get; set; } = "[]";
    public string QuickNotesJson { get; set; } = "[]";
    public string Summary { get; set; } = string.Empty;
    public string StarterPlaygroundCode { get; set; } = string.Empty;

    public bool IsPublished { get; set; } = true;

    public ICollection<LessonExample> Examples { get; set; } = new List<LessonExample>();
    public ICollection<PracticeExercise> Exercises { get; set; } = new List<PracticeExercise>();
    public ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();
    public ICollection<UserProgress> UserProgresses { get; set; } = new List<UserProgress>();
}

public class LessonExample : BaseEntity
{
    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "Real-World"; // e.g., Employee Management, Auth, Inventory, E-commerce
    public string DescriptionHinglish { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string ExpectedOutput { get; set; } = string.Empty;
    public bool IsProductionStyle { get; set; } = false;
    public int OrderIndex { get; set; }
}

public class PracticeExercise : BaseEntity
{
    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string ProblemStatementHinglish { get; set; } = string.Empty;
    public string StarterCode { get; set; } = string.Empty;
    public string SolutionCode { get; set; } = string.Empty;
    public string ExpectedOutput { get; set; } = string.Empty;
    public string HintHinglish { get; set; } = string.Empty;
    public DifficultyLevel DifficultyLevel { get; set; } = DifficultyLevel.Beginner;
    public int Points { get; set; } = 10;
    public int OrderIndex { get; set; }
    public bool IsActive { get; set; } = true;
}

public class QuizQuestion : BaseEntity
{
    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public string QuestionText { get; set; } = string.Empty;
    public string? CodeSnippet { get; set; }
    public string ExplanationHinglish { get; set; } = string.Empty;
    public int Points { get; set; } = 5;
    public int OrderIndex { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<QuizOption> Options { get; set; } = new List<QuizOption>();
}

public class QuizOption : BaseEntity
{
    public int QuizQuestionId { get; set; }
    public QuizQuestion QuizQuestion { get; set; } = null!;

    public string OptionText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public int OrderIndex { get; set; }
}

public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Learner";
    public bool IsActive { get; set; } = true;

    public ICollection<UserProgress> ProgressRecords { get; set; } = new List<UserProgress>();
    public ICollection<CodeSubmission> CodeSubmissions { get; set; } = new List<CodeSubmission>();
    public ICollection<UserQuizAttempt> QuizAttempts { get; set; } = new List<UserQuizAttempt>();
}

public class UserProgress : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public ProgressStatus Status { get; set; } = ProgressStatus.InProgress;
    public int TimeSpentMinutes { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public class CodeSubmission : BaseEntity
{
    public int? UserId { get; set; }
    public User? User { get; set; }

    public int? LessonId { get; set; }
    public int? ExerciseId { get; set; }

    public string SourceCode { get; set; } = string.Empty;
    public string? StandardInput { get; set; }
    public string? StandardOutput { get; set; }
    public string? StandardError { get; set; }
    public int ExitCode { get; set; }
    public long ExecutionTimeMs { get; set; }
    public ExecutionStatus Status { get; set; }
    public bool? PassedValidation { get; set; }
    public string ClientIpHash { get; set; } = string.Empty;
}

public class UserQuizAttempt : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public int ScorePercentage { get; set; }
    public string AnswersJson { get; set; } = "[]";
    public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;
}
