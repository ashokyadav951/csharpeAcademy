export enum DifficultyLevel {
  Beginner = 'Beginner',
  Intermediate = 'Intermediate',
  Advanced = 'Advanced',
  Professional = 'Professional',
}

export enum ProgressStatus {
  NotStarted = 0,
  InProgress = 1,
  Completed = 2,
}

export enum ExecutionStatus {
  Success = 'Success',
  CompilationError = 'CompilationError',
  RuntimeError = 'RuntimeError',
  Timeout = 'Timeout',
  OutputLimitExceeded = 'OutputLimitExceeded',
  RunnerUnavailable = 'RunnerUnavailable',
  ValidationError = 'ValidationError',
}
