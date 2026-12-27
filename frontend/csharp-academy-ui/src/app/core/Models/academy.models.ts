export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors?: string[];
  timestamp: string;
}

export interface LessonSummary {
  id: number;
  moduleId: number;
  moduleSlug: string;
  title: string;
  slug: string;
  orderIndex: number;
  difficultyLevel: string;
  estimatedMinutes: number;
  shortSummary: string;
  exampleCount: number;
  exerciseCount: number;
  quizCount: number;
  isCompleted: boolean;
}

export interface CourseModule {
  id: number;
  title: string;
  slug: string;
  moduleCode: string;
  description: string;
  iconClass: string;
  difficultyLevel: string;
  orderIndex: number;
  estimatedHours: number;
  isPublished: boolean;
  lessonCount: number;
  lessons: LessonSummary[];
}

export interface LineExplanation {
  line: string;
  explanation: string;
}

export interface CommonMistake {
  title: string;
  wrongCode: string;
  fixCode: string;
  explanation: string;
}

export interface LessonNavLink {
  title: string;
  slug: string;
  orderIndex: number;
}

export interface LessonExample {
  id: number;
  lessonId: number;
  title: string;
  category: string;
  descriptionHinglish: string;
  code: string;
  expectedOutput: string;
  isProductionStyle: boolean;
  orderIndex: number;
}

export interface PracticeExercise {
  id: number;
  lessonId: number;
  lessonTitle: string;
  lessonSlug: string;
  title: string;
  problemStatementHinglish: string;
  starterCode: string;
  expectedOutput: string;
  hintHinglish: string;
  difficultyLevel: string;
  points: number;
  orderIndex: number;
}

export interface LessonDetail {
  id: number;
  moduleId: number;
  moduleTitle: string;
  moduleSlug: string;
  title: string;
  slug: string;
  orderIndex: number;
  difficultyLevel: string;
  estimatedMinutes: number;
  shortSummary: string;
  learningObjectives: string[];
  whatIsConcept: string;
  whyWeNeedIt: string;
  hinglishExplanation: string;
  englishTechnicalDefinition: string;
  syntaxCode: string;
  basicExampleCode: string;
  lineByLineExplanation: LineExplanation[];
  expectedOutput: string;
  howItWorksInternally: string;
  aspNetCoreUsage: string;
  aspNetCoreCodeExample: string;
  commonMistakes: CommonMistake[];
  bestPractices: string[];
  quickNotes: string[];
  summary: string;
  starterPlaygroundCode: string;
  examples: LessonExample[];
  exercises: PracticeExercise[];
  quizCount: number;
  previousLesson?: LessonNavLink | null;
  nextLesson?: LessonNavLink | null;
}

export interface CodeExecutionResponse {
  status: string;
  standardOutput: string;
  standardError: string;
  compilerErrors: string[];
  exitCode: number;
  executionTimeMs: number;
  isSuccess: boolean;
  friendlyHintHinglish?: string;
}

export interface ExerciseSubmitResult {
  exerciseId: number;
  passed: boolean;
  feedbackHinglish: string;
  expectedOutput: string;
  actualOutput: string;
  execution: CodeExecutionResponse;
  pointsEarned: number;
}

export interface QuizOption {
  id: number;
  optionText: string;
  orderIndex: number;
}

export interface QuizQuestion {
  id: number;
  lessonId: number;
  questionText: string;
  codeSnippet?: string | null;
  points: number;
  orderIndex: number;
  options: QuizOption[];
}

export interface QuizQuestionResult {
  questionId: number;
  isCorrect: boolean;
  selectedOptionId: number;
  correctOptionId: number;
  explanationHinglish: string;
}

export interface QuizSubmitResult {
  lessonId: number;
  totalQuestions: number;
  correctAnswers: number;
  scorePercentage: number;
  passed: boolean;
  messageHinglish: string;
  questionResults: QuizQuestionResult[];
}

export interface LessonProgress {
  lessonId: number;
  lessonTitle: string;
  lessonSlug: string;
  moduleTitle: string;
  status: string;
  timeSpentMinutes: number;
  completedAt?: string | null;
}

export interface OverallProgress {
  totalPublishedLessons: number;
  completedLessons: number;
  inProgressLessons: number;
  completionPercentage: number;
  totalTimeSpentMinutes: number;
  quizAttemptsCount: number;
  averageQuizScore: number;
  codeExecutionsCount: number;
  lessons: LessonProgress[];
}
