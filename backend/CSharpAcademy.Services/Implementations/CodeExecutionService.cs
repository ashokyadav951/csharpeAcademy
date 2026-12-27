using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using CSharpAcademy.Data;
using CSharpAcademy.Models.DTOs;
using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using CSharpAcademy.Services.Interfaces;
using CSharpAcademy.Services.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CSharpAcademy.Services.Implementations;

/// <summary>
/// Forwards user C# code to the isolated CSharpAcademy.Runner service.
/// NEVER compiles or executes user code inside the main API process.
/// </summary>
public class CodeExecutionService : ICodeExecutionService
{
    private readonly HttpClient _http;
    private readonly AppDbContext _db;
    private readonly RunnerOptions _options;
    private readonly ILogger<CodeExecutionService> _logger;

    public CodeExecutionService(
        HttpClient http,
        AppDbContext db,
        IOptions<RunnerOptions> options,
        ILogger<CodeExecutionService> logger)
    {
        _http = http;
        _db = db;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<CodeExecutionResponseDto> ExecuteAsync(
        CodeExecutionRequestDto request,
        int? userId,
        string clientIp,
        int? exerciseId = null,
        CancellationToken ct = default)
    {
        if (Encoding.UTF8.GetByteCount(request.SourceCode) > _options.MaxSourceCodeBytes)
        {
            return new CodeExecutionResponseDto
            {
                Status = ExecutionStatus.ValidationError.ToString(),
                StandardError = "Source code exceeds maximum allowed size (64 KB).",
                IsSuccess = false,
                ExitCode = -1,
                FriendlyHintHinglish = "Code size 64 KB limit se chhota rakhein."
            };
        }

        CodeExecutionResponseDto response;
        try
        {
            using var msg = new HttpRequestMessage(HttpMethod.Post, "/internal/execute")
            {
                Content = JsonContent.Create(new
                {
                    sourceCode = request.SourceCode,
                    standardInput = request.StandardInput ?? string.Empty
                })
            };
            msg.Headers.Add("X-Runner-Key", _options.ApiKey);

            using var httpResponse = await _http.SendAsync(msg, ct);
            if (!httpResponse.IsSuccessStatusCode)
            {
                string body = await httpResponse.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("Runner returned non-success status {StatusCode}: {Body}", httpResponse.StatusCode, body);
                response = new CodeExecutionResponseDto
                {
                    Status = ExecutionStatus.RunnerUnavailable.ToString(),
                    StandardError = $"Isolated Runner returned HTTP {(int)httpResponse.StatusCode}.",
                    ExitCode = -1,
                    IsSuccess = false,
                    FriendlyHintHinglish = "Code Runner service ne error return kiya. Runner logs aur X-Runner-Key configuration check karein."
                };
            }
            else
            {
                response = await httpResponse.Content.ReadFromJsonAsync<CodeExecutionResponseDto>(cancellationToken: ct)
                    ?? new CodeExecutionResponseDto
                    {
                        Status = ExecutionStatus.RunnerUnavailable.ToString(),
                        StandardError = "Empty response from isolated runner.",
                        ExitCode = -1,
                        IsSuccess = false
                    };

                if (!response.IsSuccess && string.IsNullOrEmpty(response.FriendlyHintHinglish))
                {
                    response.FriendlyHintHinglish = BuildHinglishErrorHint(response.StandardError, response.CompilerErrors);
                }
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or OperationCanceledException)
        {
            _logger.LogWarning(ex, "Isolated C# Runner is unreachable at {BaseUrl}", _options.BaseUrl);
            response = new CodeExecutionResponseDto
            {
                Status = ExecutionStatus.RunnerUnavailable.ToString(),
                StandardError = $"Isolated C# Runner service ({_options.BaseUrl}) is not reachable. Security policy prohibits executing user code inside the main API process.",
                ExitCode = -1,
                IsSuccess = false,
                FriendlyHintHinglish = "Real C# compilation ke liye isolated `CSharpAcademy.Runner` container/service start karein (Docker Desktop start karke `docker compose up runner`, ya local runner service port 5150 par run karein)."
            };
        }

        // Persist audit log (never skip audit trail)
        try
        {
            var statusEnum = Enum.TryParse<ExecutionStatus>(response.Status, out var parsed)
                ? parsed
                : ExecutionStatus.RuntimeError;

            _db.CodeSubmissions.Add(new CodeSubmission
            {
                UserId = userId,
                LessonId = request.LessonId,
                ExerciseId = exerciseId,
                SourceCode = request.SourceCode,
                StandardInput = request.StandardInput,
                StandardOutput = response.StandardOutput.Length > 8000 ? response.StandardOutput[..8000] : response.StandardOutput,
                StandardError = response.StandardError.Length > 8000 ? response.StandardError[..8000] : response.StandardError,
                ExitCode = response.ExitCode,
                ExecutionTimeMs = response.ExecutionTimeMs,
                Status = statusEnum,
                ClientIpHash = HashIp(clientIp)
            });
            await _db.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist CodeSubmission audit record.");
        }

        return response;
    }

    private static string BuildHinglishErrorHint(string stderr, List<string> compilerErrors)
    {
        string combined = stderr + " " + string.Join(" ", compilerErrors);
        if (combined.Contains("CS1002")) return "Hint: Kisi statement ke end mein semicolon (`;`) missing hai!";
        if (combined.Contains("CS1513")) return "Hint: Closing curly brace (`}`) missing hai — saare `{ }` match karein!";
        if (combined.Contains("CS0103")) return "Hint: Koi variable ya class name exist nahi karta — spelling aur Capital/lowercase (case sensitivity) check karein!";
        if (combined.Contains("CS5001")) return "Hint: Entry point `static void Main()` missing hai ya lowercase `main()` likh diya gaya hai!";
        if (combined.Contains("CS0029")) return "Hint: Type mismatch — jaise string ko directly int mein assign karna! `TryParse()` check karein.";
        if (combined.Contains("CS0246")) return "Hint: Type ya namespace nahi mila — upar `using System;` add karein ya spelling verify karein!";
        if (combined.Contains("CS1012")) return "Hint: String text ke liye double quotes `\" \"` use karein, single quotes `' '` sirf 1 char ke liye hote hain.";
        return "Compiler/Runtime error message dhyan se padhein — line number exact galti batata hai.";
    }

    private static string HashIp(string ip)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes($"csa:{ip}"));
        return Convert.ToHexString(hash)[..24];
    }
}
