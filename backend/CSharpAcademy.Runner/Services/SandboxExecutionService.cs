using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;

namespace CSharpAcademy.Runner.Services;

public class SandboxOptions
{
    public const string SectionName = "Sandbox";
    public string ApiKey { get; set; } = "dev-local-runner-key-change-in-prod";
    public string WorkRoot { get; set; } = Path.Combine(Path.GetTempPath(), "csa-sandbox-jobs");
    public string TemplateProjectPath { get; set; } = string.Empty;
    public int MaxConcurrency { get; set; } = 4;
    public int CompileTimeoutSeconds { get; set; } = 15;
    public int RunTimeoutSeconds { get; set; } = 5;
    public int MaxSourceCodeBytes { get; set; } = 65536;
    public int MaxStdoutBytes { get; set; } = 65536;
    public int MaxStderrBytes { get; set; } = 32768;
    public bool RequireIsolatedEnvironment { get; set; } = false;
}

public class RunnerExecuteRequest
{
    public string SourceCode { get; set; } = string.Empty;
    public string? StandardInput { get; set; }
}

public class RunnerExecuteResponse
{
    public string Status { get; set; } = "Success";
    public string StandardOutput { get; set; } = string.Empty;
    public string StandardError { get; set; } = string.Empty;
    public List<string> CompilerErrors { get; set; } = new();
    public int ExitCode { get; set; }
    public long ExecutionTimeMs { get; set; }
    public bool IsSuccess { get; set; }
}

public class RunnerAuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly byte[] _expectedKeyBytes;

    public RunnerAuthMiddleware(RequestDelegate next, IOptions<SandboxOptions> options)
    {
        _next = next;
        _expectedKeyBytes = Encoding.UTF8.GetBytes(options.Value.ApiKey);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/health"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue("X-Runner-Key", out var provided) ||
            string.IsNullOrEmpty(provided))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Missing X-Runner-Key header." });
            return;
        }

        byte[] providedBytes = Encoding.UTF8.GetBytes(provided.ToString());
        if (!CryptographicOperations.FixedTimeEquals(providedBytes, _expectedKeyBytes))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid X-Runner-Key." });
            return;
        }

        await _next(context);
    }
}

public class SandboxExecutionService
{
    private readonly SandboxOptions _options;
    private readonly SemaphoreSlim _semaphore;
    private readonly ILogger<SandboxExecutionService> _logger;
    private static readonly Regex CompilerErrorRegex = new(@"\berror\s+CS\d{4}:.+", RegexOptions.Compiled);

    private const string SandboxCsproj = """
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <RestorePackagesPath>{RESTORE_PATH}</RestorePackagesPath>
  </PropertyGroup>
</Project>
""";

    public SandboxExecutionService(IOptions<SandboxOptions> options, ILogger<SandboxExecutionService> logger)
    {
        _options = options.Value;
        _semaphore = new SemaphoreSlim(Math.Max(1, _options.MaxConcurrency));
        _logger = logger;
        Directory.CreateDirectory(_options.WorkRoot);
    }

    public async Task<RunnerExecuteResponse> ExecuteAsync(RunnerExecuteRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.SourceCode))
        {
            return Fail("ValidationError", "Source code cannot be empty.", -1);
        }

        if (Encoding.UTF8.GetByteCount(request.SourceCode) > _options.MaxSourceCodeBytes)
        {
            return Fail("ValidationError", $"Source code exceeds {_options.MaxSourceCodeBytes} bytes.", -1);
        }

        bool entered = await _semaphore.WaitAsync(TimeSpan.FromSeconds(5), ct);
        if (!entered)
        {
            return Fail("RunnerUnavailable", "Runner is busy handling maximum concurrent submissions. Try again shortly.", -1);
        }

        string jobId = Guid.NewGuid().ToString("N");
        string jobDir = Path.Combine(_options.WorkRoot, $"job-{jobId}");
        string outDir = Path.Combine(jobDir, "out");
        var totalWatch = Stopwatch.StartNew();

        try
        {
            Directory.CreateDirectory(jobDir);
            Directory.CreateDirectory(outDir);

            string restoreDir = Path.Combine(_options.WorkRoot, ".nuget-empty");
            Directory.CreateDirectory(restoreDir);
            string nugetConfigPath = Path.Combine(jobDir, "NuGet.Config");
            await File.WriteAllTextAsync(nugetConfigPath, """
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <clear />
  </packageSources>
</configuration>
""", Encoding.UTF8, ct);

            // Pin sandbox build to installed .NET 8 SDK so net8.0 targeting packs resolve 100% offline
            await File.WriteAllTextAsync(Path.Combine(jobDir, "global.json"), """
{
  "sdk": {
    "version": "8.0.100",
    "rollForward": "latestFeature"
  }
}
""", Encoding.UTF8, ct);

            // Copy pre-warmed project assets if baked in Docker image, otherwise use clean SDK-only console csproj
            if (!string.IsNullOrWhiteSpace(_options.TemplateProjectPath) && Directory.Exists(_options.TemplateProjectPath))
            {
                CopyDirectory(_options.TemplateProjectPath, jobDir);
            }
            else
            {
                await File.WriteAllTextAsync(
                    Path.Combine(jobDir, "SandboxApp.csproj"),
                    SandboxCsproj.Replace("{RESTORE_PATH}", restoreDir),
                    ct);
            }

            string programPath = Path.Combine(jobDir, "Program.cs");
            await File.WriteAllTextAsync(programPath, request.SourceCode, Encoding.UTF8, ct);

            // Step 1: Compile offline (restore once via empty offline NuGet.Config if assets missing)
            if (!File.Exists(Path.Combine(jobDir, "obj", "project.assets.json")))
            {
                var restoreResult = await RunProcessAsync(
                    "dotnet",
                    $"restore --configfile \"{nugetConfigPath}\" --nologo -v q",
                    jobDir,
                    stdin: null,
                    timeout: TimeSpan.FromSeconds(_options.CompileTimeoutSeconds),
                    ct);

                if (restoreResult.ExitCode != 0)
                {
                    return new RunnerExecuteResponse
                    {
                        Status = "CompilationError",
                        StandardError = Truncate((restoreResult.StdErr + "\n" + restoreResult.StdOut).Trim(), _options.MaxStderrBytes, out _),
                        ExitCode = restoreResult.ExitCode,
                        ExecutionTimeMs = totalWatch.ElapsedMilliseconds,
                        IsSuccess = false
                    };
                }
            }

            string buildArgs = $"build --no-restore --nologo -v q -c Release -o \"{outDir}\"";

            var buildResult = await RunProcessAsync(
                "dotnet",
                buildArgs,
                jobDir,
                stdin: null,
                timeout: TimeSpan.FromSeconds(_options.CompileTimeoutSeconds),
                ct);

            if (buildResult.TimedOut)
            {
                return new RunnerExecuteResponse
                {
                    Status = "Timeout",
                    StandardError = $"Compilation exceeded {_options.CompileTimeoutSeconds}s limit.",
                    ExitCode = -1,
                    ExecutionTimeMs = totalWatch.ElapsedMilliseconds,
                    IsSuccess = false
                };
            }

            if (buildResult.ExitCode != 0)
            {
                string combined = (buildResult.StdErr + "\n" + buildResult.StdOut).Trim();
                var errors = ExtractCompilerErrors(combined);
                return new RunnerExecuteResponse
                {
                    Status = "CompilationError",
                    StandardError = Truncate(combined, _options.MaxStderrBytes, out _),
                    CompilerErrors = errors,
                    ExitCode = buildResult.ExitCode,
                    ExecutionTimeMs = totalWatch.ElapsedMilliseconds,
                    IsSuccess = false
                };
            }

            string dllPath = Path.Combine(outDir, "SandboxApp.dll");
            if (!File.Exists(dllPath))
            {
                return Fail("CompilationError", "Compiled assembly SandboxApp.dll was not produced.", -1, totalWatch.ElapsedMilliseconds);
            }

            // Step 2: Execute compiled assembly with strict timeout & output caps
            var runWatch = Stopwatch.StartNew();
            var runResult = await RunProcessAsync(
                "dotnet",
                $"\"{dllPath}\"",
                outDir,
                stdin: request.StandardInput,
                timeout: TimeSpan.FromSeconds(_options.RunTimeoutSeconds),
                ct);
            runWatch.Stop();

            if (runResult.TimedOut)
            {
                return new RunnerExecuteResponse
                {
                    Status = "Timeout",
                    StandardOutput = runResult.StdOut,
                    StandardError = $"Program execution exceeded {_options.RunTimeoutSeconds}s timeout (possible infinite loop).",
                    ExitCode = -1,
                    ExecutionTimeMs = runWatch.ElapsedMilliseconds,
                    IsSuccess = false
                };
            }

            if (runResult.OutputTruncated)
            {
                return new RunnerExecuteResponse
                {
                    Status = "OutputLimitExceeded",
                    StandardOutput = runResult.StdOut + "\n... [Output truncated: limit exceeded]",
                    StandardError = runResult.StdErr,
                    ExitCode = runResult.ExitCode,
                    ExecutionTimeMs = runWatch.ElapsedMilliseconds,
                    IsSuccess = false
                };
            }

            bool ok = runResult.ExitCode == 0;
            return new RunnerExecuteResponse
            {
                Status = ok ? "Success" : "RuntimeError",
                StandardOutput = runResult.StdOut,
                StandardError = runResult.StdErr,
                ExitCode = runResult.ExitCode,
                ExecutionTimeMs = runWatch.ElapsedMilliseconds,
                IsSuccess = ok
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sandbox job {JobId} failed unexpectedly.", jobId);
            return Fail("RuntimeError", "Execution failed inside runner sandbox.", -1, totalWatch.ElapsedMilliseconds);
        }
        finally
        {
            _semaphore.Release();
            TryDeleteDirectory(jobDir);
        }
    }

    private async Task<ProcessOutcome> RunProcessAsync(
        string fileName,
        string arguments,
        string workingDirectory,
        string? stdin,
        TimeSpan timeout,
        CancellationToken outerCt)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            WorkingDirectory = workingDirectory,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        // Defense in depth: strip inherited environment variables so zero secrets leak
        string? pathEnv = Environment.GetEnvironmentVariable("PATH");
        string? dotnetRoot = Environment.GetEnvironmentVariable("DOTNET_ROOT");
        string? sysRoot = Environment.GetEnvironmentVariable("SystemRoot");
        string? sysDrive = Environment.GetEnvironmentVariable("SystemDrive");
        string? progData = Environment.GetEnvironmentVariable("ProgramData");
        string? progFiles = Environment.GetEnvironmentVariable("ProgramFiles");
        psi.Environment.Clear();
        if (!string.IsNullOrEmpty(pathEnv)) psi.Environment["PATH"] = pathEnv;
        if (!string.IsNullOrEmpty(dotnetRoot)) psi.Environment["DOTNET_ROOT"] = dotnetRoot;
        if (!string.IsNullOrEmpty(sysRoot)) psi.Environment["SystemRoot"] = sysRoot;
        if (!string.IsNullOrEmpty(sysDrive)) psi.Environment["SystemDrive"] = sysDrive;
        if (!string.IsNullOrEmpty(progData)) psi.Environment["ProgramData"] = progData;
        if (!string.IsNullOrEmpty(progFiles)) psi.Environment["ProgramFiles"] = progFiles;
        psi.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
        psi.Environment["DOTNET_SKIP_FIRST_TIME_EXPERIENCE"] = "1";
        psi.Environment["DOTNET_ADD_GLOBAL_TOOLS_TO_PATH"] = "0";
        psi.Environment["DOTNET_NOLOGO"] = "1";
        psi.Environment["DOTNET_CLI_HOME"] = workingDirectory;
        psi.Environment["HOME"] = workingDirectory;
        psi.Environment["USERPROFILE"] = workingDirectory;
        psi.Environment["APPDATA"] = workingDirectory;
        psi.Environment["LOCALAPPDATA"] = workingDirectory;
        psi.Environment["NUGET_PACKAGES"] = Path.Combine(workingDirectory, ".nuget");
        psi.Environment["NUGET_HTTP_CACHE_PATH"] = Path.Combine(workingDirectory, ".nuget-http");
        psi.Environment["TEMP"] = workingDirectory;
        psi.Environment["TMP"] = workingDirectory;

        using var process = new Process { StartInfo = psi };
        process.Start();

        try
        {
            if (stdin is not null)
            {
                await process.StandardInput.WriteAsync(stdin);
            }
            process.StandardInput.Close();
        }
        catch (IOException)
        {
            // Process may exit before reading stdin
        }

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(outerCt);
        cts.CancelAfter(timeout);

        bool stdoutTruncated = false;
        bool stderrTruncated = false;
        var stdoutTask = ReadBoundedAsync(process.StandardOutput, _options.MaxStdoutBytes);
        var stderrTask = ReadBoundedAsync(process.StandardError, _options.MaxStderrBytes);

        try
        {
            await process.WaitForExitAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            try { process.Kill(entireProcessTree: true); } catch { /* ignore */ }
            return new ProcessOutcome(true, false, string.Empty, string.Empty, -1);
        }

        var stdoutRes = await stdoutTask;
        var stderrRes = await stderrTask;
        stdoutTruncated = stdoutRes.Truncated;
        stderrTruncated = stderrRes.Truncated;

        return new ProcessOutcome(false, stdoutTruncated || stderrTruncated, stdoutRes.Text, stderrRes.Text, process.ExitCode);
    }

    private static async Task<(string Text, bool Truncated)> ReadBoundedAsync(StreamReader reader, int maxBytes)
    {
        var sb = new StringBuilder();
        char[] buffer = new char[1024];
        int totalChars = 0;
        bool truncated = false;

        int read;
        while ((read = await reader.ReadAsync(buffer, 0, buffer.Length)) > 0)
        {
            if (totalChars + read > maxBytes)
            {
                int remaining = Math.Max(0, maxBytes - totalChars);
                if (remaining > 0) sb.Append(buffer, 0, remaining);
                truncated = true;
                break;
            }
            sb.Append(buffer, 0, read);
            totalChars += read;
        }
        return (sb.ToString(), truncated);
    }

    private static List<string> ExtractCompilerErrors(string raw)
    {
        var list = new List<string>();
        foreach (string line in raw.Split('\n'))
        {
            string trimmed = line.Trim();
            if (CompilerErrorRegex.IsMatch(trimmed) && !list.Contains(trimmed))
                list.Add(trimmed);
        }
        return list;
    }

    private static string Truncate(string input, int maxChars, out bool truncated)
    {
        if (input.Length <= maxChars)
        {
            truncated = false;
            return input;
        }
        truncated = true;
        return input[..maxChars] + "\n... [truncated]";
    }

    private static void CopyDirectory(string source, string dest)
    {
        foreach (string dir in Directory.GetDirectories(source, "*", SearchOption.AllDirectories))
        {
            Directory.CreateDirectory(dir.Replace(source, dest));
        }
        foreach (string file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
        {
            File.Copy(file, file.Replace(source, dest), overwrite: true);
        }
    }

    private static void TryDeleteDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path))
                Directory.Delete(path, recursive: true);
        }
        catch { /* Best-effort cleanup */ }
    }

    private static RunnerExecuteResponse Fail(string status, string error, int exitCode, long ms = 0) => new()
    {
        Status = status,
        StandardError = error,
        ExitCode = exitCode,
        ExecutionTimeMs = ms,
        IsSuccess = false
    };

    private record ProcessOutcome(bool TimedOut, bool OutputTruncated, string StdOut, string StdErr, int ExitCode);
}
