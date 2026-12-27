using CSharpAcademy.Models.Common;
using CSharpAcademy.Models.DTOs;
using CSharpAcademy.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CSharpAcademy.API.Controllers;

[ApiController]
[Route("api/modules")]
public class ModulesController : ControllerBase
{
    private readonly IModuleService _modules;
    private readonly IProgressService _progress;

    public ModulesController(IModuleService modules, IProgressService progress)
    {
        _modules = modules;
        _progress = progress;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<CourseModuleDto>>>> GetAll(CancellationToken ct)
    {
        int userId = await _progress.GetDefaultUserIdAsync(ct);
        var data = await _modules.GetAllModulesAsync(userId, ct);
        return Ok(ApiResponse<List<CourseModuleDto>>.Ok(data));
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<ApiResponse<CourseModuleDto>>> GetBySlug(string slug, CancellationToken ct)
    {
        int userId = await _progress.GetDefaultUserIdAsync(ct);
        var module = await _modules.GetModuleBySlugAsync(slug, userId, ct);
        if (module is null)
            return NotFound(ApiResponse<CourseModuleDto>.Fail($"Module '{slug}' nahi mila."));
        return Ok(ApiResponse<CourseModuleDto>.Ok(module));
    }
}

[ApiController]
[Route("api/lessons")]
public class LessonsController : ControllerBase
{
    private readonly ILessonService _lessons;
    private readonly IExerciseService _exercises;
    private readonly IQuizService _quiz;
    private readonly IProgressService _progress;

    public LessonsController(
        ILessonService lessons,
        IExerciseService exercises,
        IQuizService quiz,
        IProgressService progress)
    {
        _lessons = lessons;
        _exercises = exercises;
        _quiz = quiz;
        _progress = progress;
    }

    [HttpGet("module/{moduleSlug}")]
    public async Task<ActionResult<ApiResponse<List<LessonSummaryDto>>>> GetByModule(string moduleSlug, CancellationToken ct)
    {
        int userId = await _progress.GetDefaultUserIdAsync(ct);
        var data = await _lessons.GetLessonsByModuleSlugAsync(moduleSlug, userId, ct);
        return Ok(ApiResponse<List<LessonSummaryDto>>.Ok(data));
    }

    [HttpGet("search")]
    public async Task<ActionResult<ApiResponse<List<LessonSummaryDto>>>> Search([FromQuery] string q, CancellationToken ct)
    {
        int userId = await _progress.GetDefaultUserIdAsync(ct);
        var data = await _lessons.SearchLessonsAsync(q ?? string.Empty, userId, ct);
        return Ok(ApiResponse<List<LessonSummaryDto>>.Ok(data));
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<ApiResponse<LessonDetailDto>>> GetBySlug(string slug, CancellationToken ct)
    {
        var lesson = await _lessons.GetLessonBySlugAsync(slug, ct);
        if (lesson is null)
            return NotFound(ApiResponse<LessonDetailDto>.Fail($"Lesson '{slug}' nahi mila."));
        return Ok(ApiResponse<LessonDetailDto>.Ok(lesson));
    }

    [HttpGet("{lessonId:int}/examples")]
    public async Task<ActionResult<ApiResponse<List<LessonExampleDto>>>> GetExamples(int lessonId, CancellationToken ct)
    {
        var data = await _lessons.GetLessonExamplesAsync(lessonId, ct);
        return Ok(ApiResponse<List<LessonExampleDto>>.Ok(data));
    }

    [HttpGet("{lessonId:int}/exercises")]
    public async Task<ActionResult<ApiResponse<List<PracticeExerciseDto>>>> GetExercises(int lessonId, CancellationToken ct)
    {
        var data = await _exercises.GetExercisesByLessonIdAsync(lessonId, ct);
        return Ok(ApiResponse<List<PracticeExerciseDto>>.Ok(data));
    }

    [HttpGet("{lessonId:int}/quiz")]
    public async Task<ActionResult<ApiResponse<List<QuizQuestionDto>>>> GetQuiz(int lessonId, CancellationToken ct)
    {
        var data = await _quiz.GetQuizByLessonIdAsync(lessonId, ct);
        return Ok(ApiResponse<List<QuizQuestionDto>>.Ok(data));
    }
}

[ApiController]
[Route("api/code")]
public class CodeController : ControllerBase
{
    private readonly ICodeExecutionService _executor;
    private readonly IProgressService _progress;

    public CodeController(ICodeExecutionService executor, IProgressService progress)
    {
        _executor = executor;
        _progress = progress;
    }

    [HttpPost("execute")]
    [EnableRateLimiting("CodeExecutePolicy")]
    [RequestSizeLimit(102400)] // 100 KB max request body
    public async Task<ActionResult<ApiResponse<CodeExecutionResponseDto>>> Execute(
        [FromBody] CodeExecutionRequestDto request,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<CodeExecutionResponseDto>.Fail("Invalid code execution request."));

        int userId = await _progress.GetDefaultUserIdAsync(ct);
        string clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var result = await _executor.ExecuteAsync(request, userId > 0 ? userId : null, clientIp, null, ct);
        return Ok(ApiResponse<CodeExecutionResponseDto>.Ok(result, result.IsSuccess ? "Execution succeeded." : result.Status));
    }
}

[ApiController]
[Route("api/exercises")]
public class ExercisesController : ControllerBase
{
    private readonly IExerciseService _exercises;
    private readonly IProgressService _progress;

    public ExercisesController(IExerciseService exercises, IProgressService progress)
    {
        _exercises = exercises;
        _progress = progress;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<PracticeExerciseDto>>>> GetAll(CancellationToken ct)
    {
        var data = await _exercises.GetAllExercisesAsync(ct);
        return Ok(ApiResponse<List<PracticeExerciseDto>>.Ok(data));
    }

    [HttpPost("{exerciseId:int}/submit")]
    [EnableRateLimiting("CodeExecutePolicy")]
    [RequestSizeLimit(102400)]
    public async Task<ActionResult<ApiResponse<ExerciseSubmitResultDto>>> Submit(
        int exerciseId,
        [FromBody] ExerciseSubmitRequestDto request,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<ExerciseSubmitResultDto>.Fail("Invalid exercise submission."));

        int userId = await _progress.GetDefaultUserIdAsync(ct);
        string clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var result = await _exercises.SubmitExerciseAsync(exerciseId, request, userId > 0 ? userId : null, clientIp, ct);
        if (result is null)
            return NotFound(ApiResponse<ExerciseSubmitResultDto>.Fail($"Exercise #{exerciseId} nahi mila."));

        return Ok(ApiResponse<ExerciseSubmitResultDto>.Ok(result, result.FeedbackHinglish));
    }
}

[ApiController]
[Route("api/quiz")]
public class QuizController : ControllerBase
{
    private readonly IQuizService _quiz;
    private readonly IProgressService _progress;

    public QuizController(IQuizService quiz, IProgressService progress)
    {
        _quiz = quiz;
        _progress = progress;
    }

    [HttpPost("submit")]
    public async Task<ActionResult<ApiResponse<QuizSubmitResultDto>>> Submit(
        [FromBody] QuizSubmitRequestDto request,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<QuizSubmitResultDto>.Fail("Invalid quiz submission."));

        int userId = await _progress.GetDefaultUserIdAsync(ct);
        var result = await _quiz.SubmitQuizAsync(request, userId, ct);
        if (result is null)
            return NotFound(ApiResponse<QuizSubmitResultDto>.Fail($"Lesson #{request.LessonId} ke liye quiz questions nahi mile."));

        return Ok(ApiResponse<QuizSubmitResultDto>.Ok(result, result.MessageHinglish));
    }
}

[ApiController]
[Route("api/progress")]
public class ProgressController : ControllerBase
{
    private readonly IProgressService _progress;

    public ProgressController(IProgressService progress) => _progress = progress;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<OverallProgressDto>>> Get(CancellationToken ct)
    {
        int userId = await _progress.GetDefaultUserIdAsync(ct);
        var data = await _progress.GetOverallProgressAsync(userId, ct);
        return Ok(ApiResponse<OverallProgressDto>.Ok(data));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<LessonProgressDto>>> Save(
        [FromBody] ProgressUpdateRequestDto request,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<LessonProgressDto>.Fail("Invalid progress payload."));

        int userId = await _progress.GetDefaultUserIdAsync(ct);
        var result = await _progress.UpsertProgressAsync(userId, request, ct);
        if (result is null)
            return NotFound(ApiResponse<LessonProgressDto>.Fail($"Lesson #{request.LessonId} nahi mila."));

        return Ok(ApiResponse<LessonProgressDto>.Ok(result, "Progress saved successfully!"));
    }
}
