using System.ComponentModel.DataAnnotations;
using CSharpAcademy.Models.Enums;

namespace CSharpAcademy.Models.DTOs;

public class CourseModuleDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ModuleCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconClass { get; set; } = string.Empty;
    public string DifficultyLevel { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
    public int EstimatedHours { get; set; }
    public bool IsPublished { get; set; }
    public int LessonCount { get; set; }
    public List<LessonSummaryDto> Lessons { get; set; } = new();
}

public class LessonSummaryDto
{
    public int Id { get; set; }
    public int ModuleId { get; set; }
    public string ModuleSlug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
    public string DifficultyLevel { get; set; } = string.Empty;
    public int EstimatedMinutes { get; set; }
    public string ShortSummary { get; set; } = string.Empty;
    public int ExampleCount { get; set; }
    public int ExerciseCount { get; set; }
    public int QuizCount { get; set; }
    public bool IsCompleted { get; set; }
}

public class LineExplanationDto
{
    public string Line { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
}

public class CommonMistakeDto
{
    public string Title { get; set; } = string.Empty;
    public string WrongCode { get; set; } = string.Empty;
    public string FixCode { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
}

public class LessonDetailDto
{
    public int Id { get; set; }
    public int ModuleId { get; set; }
    public string ModuleTitle { get; set; } = string.Empty;
    public string ModuleSlug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
    public string DifficultyLevel { get; set; } = string.Empty;
    public int EstimatedMinutes { get; set; }
    public string ShortSummary { get; set; } = string.Empty;
    public List<string> LearningObjectives { get; set; } = new();
    public string WhatIsConcept { get; set; } = string.Empty;
    public string WhyWeNeedIt { get; set; } = string.Empty;
    public string HinglishExplanation { get; set; } = string.Empty;
    public string EnglishTechnicalDefinition { get; set; } = string.Empty;
    public string SyntaxCode { get; set; } = string.Empty;
    public string BasicExampleCode { get; set; } = string.Empty;
    public List<LineExplanationDto> LineByLineExplanation { get; set; } = new();
    public string ExpectedOutput { get; set; } = string.Empty;
    public string HowItWorksInternally { get; set; } = string.Empty;
    public string AspNetCoreUsage { get; set; } = string.Empty;
    public string AspNetCoreCodeExample { get; set; } = string.Empty;
    public List<CommonMistakeDto> CommonMistakes { get; set; } = new();
    public List<string> BestPractices { get; set; } = new();
    public List<string> QuickNotes { get; set; } = new();
    public string Summary { get; set; } = string.Empty;
    public string StarterPlaygroundCode { get; set; } = string.Empty;
    public List<LessonExampleDto> Examples { get; set; } = new();
    public List<PracticeExerciseDto> Exercises { get; set; } = new();
    public int QuizCount { get; set; }
    public LessonNavLinkDto? PreviousLesson { get; set; }
    public LessonNavLinkDto? NextLesson { get; set; }
}

public class LessonNavLinkDto
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
}

public class LessonExampleDto
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string DescriptionHinglish { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string ExpectedOutput { get; set; } = string.Empty;
    public bool IsProductionStyle { get; set; }
    public int OrderIndex { get; set; }
}

public class PracticeExerciseDto
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string LessonTitle { get; set; } = string.Empty;
    public string LessonSlug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ProblemStatementHinglish { get; set; } = string.Empty;
    public string StarterCode { get; set; } = string.Empty;
    public string ExpectedOutput { get; set; } = string.Empty;
    public string HintHinglish { get; set; } = string.Empty;
    public string DifficultyLevel { get; set; } = string.Empty;
    public int Points { get; set; }
    public int OrderIndex { get; set; }
}

public class ExerciseSubmitRequestDto
{
    [Required]
    [StringLength(65536, MinimumLength = 1)]
    public string SourceCode { get; set; } = string.Empty;

    [StringLength(4096)]
    public string? StandardInput { get; set; }
}

public class ExerciseSubmitResultDto
{
    public int ExerciseId { get; set; }
    public bool Passed { get; set; }
    public string FeedbackHinglish { get; set; } = string.Empty;
    public string ExpectedOutput { get; set; } = string.Empty;
    public string ActualOutput { get; set; } = string.Empty;
    public CodeExecutionResponseDto Execution { get; set; } = new();
    public int PointsEarned { get; set; }
}

public class QuizQuestionDto
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string? CodeSnippet { get; set; }
    public int Points { get; set; }
    public int OrderIndex { get; set; }
    public List<QuizOptionDto> Options { get; set; } = new();
}

public class QuizOptionDto
{
    public int Id { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
}

public class QuizAnswerInputDto
{
    [Required]
    public int QuestionId { get; set; }
    [Required]
    public int SelectedOptionId { get; set; }
}

public class QuizSubmitRequestDto
{
    [Required]
    public int LessonId { get; set; }

    [Required]
    [MinLength(1)]
    public List<QuizAnswerInputDto> Answers { get; set; } = new();
}

public class QuizQuestionResultDto
{
    public int QuestionId { get; set; }
    public bool IsCorrect { get; set; }
    public int SelectedOptionId { get; set; }
    public int CorrectOptionId { get; set; }
    public string ExplanationHinglish { get; set; } = string.Empty;
}

public class QuizSubmitResultDto
{
    public int LessonId { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public int ScorePercentage { get; set; }
    public bool Passed { get; set; }
    public string MessageHinglish { get; set; } = string.Empty;
    public List<QuizQuestionResultDto> QuestionResults { get; set; } = new();
}

public class CodeExecutionRequestDto
{
    [Required]
    [StringLength(65536, MinimumLength = 1, ErrorMessage = "Code empty ya 64KB se bada nahi ho sakta.")]
    public string SourceCode { get; set; } = string.Empty;

    [StringLength(4096)]
    public string? StandardInput { get; set; }

    public int? LessonId { get; set; }
}

public class CodeExecutionResponseDto
{
    public string Status { get; set; } = ExecutionStatus.Success.ToString();
    public string StandardOutput { get; set; } = string.Empty;
    public string StandardError { get; set; } = string.Empty;
    public List<string> CompilerErrors { get; set; } = new();
    public int ExitCode { get; set; }
    public long ExecutionTimeMs { get; set; }
    public bool IsSuccess { get; set; }
    public string? FriendlyHintHinglish { get; set; }
}

public class ProgressUpdateRequestDto
{
    [Required]
    public int LessonId { get; set; }

    [Required]
    public ProgressStatus Status { get; set; } = ProgressStatus.Completed;

    [Range(0, 600)]
    public int TimeSpentMinutes { get; set; } = 10;
}

public class LessonProgressDto
{
    public int LessonId { get; set; }
    public string LessonTitle { get; set; } = string.Empty;
    public string LessonSlug { get; set; } = string.Empty;
    public string ModuleTitle { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int TimeSpentMinutes { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public class OverallProgressDto
{
    public int TotalPublishedLessons { get; set; }
    public int CompletedLessons { get; set; }
    public int InProgressLessons { get; set; }
    public int CompletionPercentage { get; set; }
    public int TotalTimeSpentMinutes { get; set; }
    public int QuizAttemptsCount { get; set; }
    public int AverageQuizScore { get; set; }
    public int CodeExecutionsCount { get; set; }
    public List<LessonProgressDto> Lessons { get; set; } = new();
}
