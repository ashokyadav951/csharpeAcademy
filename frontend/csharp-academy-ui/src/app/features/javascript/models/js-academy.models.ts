export type TrackId = 'beginner' | 'intermediate' | 'advanced' | 'professional';
export type RuntimeBadge = 'ECMAScript' | 'Web API' | 'Node.js';
export type ExecutionMode = 'js' | 'dom';
export type ModuleStatus = 'published' | 'preview' | 'planned';
export type Difficulty = 'Beginner' | 'Intermediate' | 'Advanced';

export type DiagramId =
  | 'runtime-layers'
  | 'memory-stack'
  | 'array-pipeline'
  | 'closure-bubble'
  | 'prototype-chain'
  | 'dom-tree'
  | 'event-bubbling'
  | 'timer-flow'
  | 'promise-lifecycle'
  | 'fetch-lifecycle'
  | 'storage-compare'
  | 'observers-flow'
  | 'event-loop'
  | 'gc-memory'
  | 'oop-pillars'
  | 'debounce-throttle'
  | 'security-layers'
  | 'polyfill-pattern'
  | 'build-pipeline'
  | 'testing-pyramid';

export interface ConfidenceMilestone {
  title: string;
  understands: string[];
  canBuild: string;
  reusedConcepts: string[];
  nextChallenge: string;
}

export interface CatalogModuleSummary {
  id: string;
  code: string;
  slug: string;
  title: string;
  track: TrackId;
  description: string;
  topics: string[];
  diagramId?: DiagramId;
  status: ModuleStatus;
  plannedLessonCount: number;
  publishedLessonCount: number;
  runtimeTags: RuntimeBadge[];
  lessons: CatalogLessonRef[];
}

export interface CatalogLessonRef {
  slug: string;
  title: string;
  durationMinutes: number;
  difficulty: Difficulty;
  runtimeBadge: RuntimeBadge;
  executionMode: ExecutionMode;
  exerciseCount: number;
  quizCount: number;
}

export interface ProjectSummary {
  id: string;
  slug: string;
  number: number;
  title: string;
  level: Difficulty;
  requiredModules: string[];
  description: string;
  features: string[];
  status: 'ready' | 'planned';
  starterHtml?: string;
  starterCss?: string;
  starterJs?: string;
  problemStatement?: string;
  milestones?: string[];
  validationRules?: string[];
  errorScenarios?: string[];
  acceptanceCriteria?: string[];
}

export interface CurriculumCatalog {
  version: string;
  title: string;
  totalPlannedModules: number;
  totalPlannedLessons: number;
  modules: CatalogModuleSummary[];
  projects: ProjectSummary[];
}

export interface CodeExample {
  title: string;
  description: string;
  mode: ExecutionMode;
  runtimeBadge: RuntimeBadge;
  code: string;
  html?: string;
  css?: string;
  expectedOutput: string;
}

export interface MistakeItem {
  title: string;
  explanation: string;
  wrongCode: string;
  fixedCode: string;
}

export interface InterviewItem {
  question: string;
  answer: string;
  difficulty: Difficulty;
}

export interface MultiTestCase {
  name?: string;
  input: unknown[];
  expected: unknown;
}

export interface MultiTestResultItem {
  index: number;
  name: string;
  passed: boolean;
  inputDisplay: string;
  expectedDisplay: string;
  actualDisplay: string;
  error?: string;
}

export interface MultiTestGradeResult {
  total: number;
  passedCount: number;
  failedCount: number;
  percentage: number;
  allPassed: boolean;
  timedOut: boolean;
  errorMessage?: string;
  durationMs: number;
  cases: MultiTestResultItem[];
}

export interface ExerciseItem {
  id: string;
  title: string;
  difficulty: Difficulty;
  prompt: string;
  mode: ExecutionMode;
  starterCode: string;
  starterHtml?: string;
  starterCss?: string;
  expectedOutput: string;
  functionName?: string;
  testCases?: MultiTestCase[];
  hint: string;
  solutionCode: string;
  solutionExplanation?: string;
  points: number;
}

export interface MiniChallenge {
  title: string;
  description: string;
  requirements: string[];
  mode: ExecutionMode;
  starterCode: string;
  starterHtml?: string;
  expectedOutput: string;
  solutionCode: string;
}

export interface QuizQuestion {
  id: string;
  question: string;
  options: [string, string, string, string];
  correctIndex: number;
  explanation: string;
}

export interface LessonData {
  slug: string;
  moduleCode: string;
  moduleTitle: string;
  orderIndex: number;
  title: string;
  summary: string;
  durationMinutes: number;
  difficulty: Difficulty;
  runtimeBadge: RuntimeBadge;
  executionMode: ExecutionMode;
  prerequisites: string[];
  diagramId?: DiagramId;
  // 15-to-20 Section Hinglish Learning Structure (new fields optional for backward compat)
  learningObjectives?: string[];
  realWorldProblem?: string;
  whatIsIt: string;
  whyWeNeedIt: string;
  realWorldUse: string;
  dailyLifeAnalogy: string;
  howItWorksInternally: string;
  syntax: string;
  basicExample: CodeExample;
  realWorldExample: CodeExample;
  stepByStepExecution: string[];
  expectedOutput: string;
  commonMistakes: MistakeItem[];
  bestPractices: string[];
  interviewQuestions: InterviewItem[];
  exercises: ExerciseItem[];
  miniChallenge: MiniChallenge;
  whatCanYouBuildNow?: string;
  nextLessonConnection?: string;
  // Quiz Questions
  quizzes: QuizQuestion[];
}

export interface ModuleData {
  moduleCode: string;
  slug: string;
  title: string;
  track: TrackId;
  confidenceMilestone?: ConfidenceMilestone;
  lessons: LessonData[];
}

export interface SandboxLogEntry {
  level: 'log' | 'info' | 'warn' | 'error' | 'table' | 'system';
  message: string;
  timestampMs: number;
}

export interface SandboxRunResult {
  runId: string;
  status: 'success' | 'error' | 'timeout' | 'stopped';
  logs: SandboxLogEntry[];
  errorMessage?: string;
  durationMs: number;
  stdoutText: string;
}

export interface QuizAttemptRecord {
  lessonSlug: string;
  score: number;
  total: number;
  percentage: number;
  answers: Record<string, number>;
  completedAt: string;
}

export type PlaygroundLevelId = 'basic' | 'intermediate' | 'advanced';
export type PlaygroundLevelStatus = 'locked' | 'available' | 'in_progress' | 'completed';

export interface PlaygroundProjectLevel {
  id: PlaygroundLevelId;
  slug: string;
  title: string;
  difficulty: Difficulty;
  recommendedMode: 'js-focus' | 'web-studio';
  estimatedMinutes: number;
  introduction: string;
  realWorldUseCase: string;
  objectives: string[];
  topics: string[];
  requirements: string[];
  expectedOutput: string;
  hints: string[];
  challenges: string[];
  completionCriteria: string[];
  starterHtml: string;
  starterCss: string;
  starterJs: string;
  solutionHtml: string;
  solutionCss: string;
  solutionJs: string;
}

export interface PlaygroundProject {
  id: string;
  slug: string;
  number: number;
  title: string;
  shortDescription: string;
  category: string;
  icon: string;
  accentColor: string;
  difficultyRange: string;
  topicsPreview: string[];
  levels: [PlaygroundProjectLevel, PlaygroundProjectLevel, PlaygroundProjectLevel];
}

export interface PlaygroundLevelProgress {
  status: Exclude<PlaygroundLevelStatus, 'locked'>;
  startedAt?: string;
  completedAt?: string;
  runs?: number;
  hintsRevealed?: number;
  solutionViewed?: boolean;
}

export interface ProgressState {
  completedLessons: string[];
  completedExercises: string[];
  quizAttempts: Record<string, QuizAttemptRecord>;
  lastVisitedLessonSlug?: string;
  savedSnippets: Record<string, string>;
  playgroundProjects?: Record<string, PlaygroundLevelProgress>;
  totalRuns: number;
  streakDays: number;
  lastActiveDate?: string;
}
