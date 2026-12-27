using CSharpAcademy.Models.DTOs;

namespace CSharpAcademy.Services.Interfaces;

public interface IModuleService
{
    Task<List<CourseModuleDto>> GetAllModulesAsync(int userId, CancellationToken ct = default);
    Task<CourseModuleDto?> GetModuleBySlugAsync(string slug, int userId, CancellationToken ct = default);
}

public interface ILessonService
{
    Task<List<LessonSummaryDto>> GetLessonsByModuleSlugAsync(string moduleSlug, int userId, CancellationToken ct = default);
    Task<LessonDetailDto?> GetLessonBySlugAsync(string slug, CancellationToken ct = default);
    Task<List<LessonExampleDto>> GetLessonExamplesAsync(int lessonId, CancellationToken ct = default);
    Task<List<LessonSummaryDto>> SearchLessonsAsync(string query, int userId, CancellationToken ct = default);
}

public interface ICodeExecutionService
{
    Task<CodeExecutionResponseDto> ExecuteAsync(CodeExecutionRequestDto request, int? userId, string clientIp, int? exerciseId = null, CancellationToken ct = default);
}

public interface IExerciseService
{
    Task<List<PracticeExerciseDto>> GetAllExercisesAsync(CancellationToken ct = default);
    Task<List<PracticeExerciseDto>> GetExercisesByLessonIdAsync(int lessonId, CancellationToken ct = default);
    Task<ExerciseSubmitResultDto?> SubmitExerciseAsync(int exerciseId, ExerciseSubmitRequestDto request, int? userId, string clientIp, CancellationToken ct = default);
}

public interface IQuizService
{
    Task<List<QuizQuestionDto>> GetQuizByLessonIdAsync(int lessonId, CancellationToken ct = default);
    Task<QuizSubmitResultDto?> SubmitQuizAsync(QuizSubmitRequestDto request, int userId, CancellationToken ct = default);
}

public interface IProgressService
{
    Task<int> GetDefaultUserIdAsync(CancellationToken ct = default);
    Task<OverallProgressDto> GetOverallProgressAsync(int userId, CancellationToken ct = default);
    Task<LessonProgressDto?> UpsertProgressAsync(int userId, ProgressUpdateRequestDto request, CancellationToken ct = default);
}
