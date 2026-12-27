namespace CSharpAcademy.Models.Enums;

public enum DifficultyLevel
{
    Beginner = 1,
    Intermediate = 2,
    Advanced = 3,
    Professional = 4
}

public enum ExecutionStatus
{
    Success = 1,
    CompilationError = 2,
    RuntimeError = 3,
    Timeout = 4,
    OutputLimitExceeded = 5,
    RunnerUnavailable = 6,
    ValidationError = 7
}

public enum ProgressStatus
{
    NotStarted = 0,
    InProgress = 1,
    Completed = 2
}
