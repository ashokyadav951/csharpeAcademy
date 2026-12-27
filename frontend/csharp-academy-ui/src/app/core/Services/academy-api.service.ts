import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map, tap } from 'rxjs';
import { API_ENDPOINTS } from '../Constant/api.constants';
import {
  ApiResponse,
  CodeExecutionResponse,
  CourseModule,
  ExerciseSubmitResult,
  LessonDetail,
  LessonExample,
  LessonProgress,
  LessonSummary,
  OverallProgress,
  PracticeExercise,
  QuizQuestion,
  QuizSubmitResult,
} from '../Models/academy.models';
import { ProgressStatus } from '../Enums/academy.enums';

@Injectable({ providedIn: 'root' })
export class AcademyApiService {
  private readonly http = inject(HttpClient);

  // Shared reactive state for instant sidebar & navbar updates
  readonly modules = signal<CourseModule[]>([]);
  readonly overallProgress = signal<OverallProgress | null>(null);
  readonly pendingPlaygroundCode = signal<string | null>(null);

  getModules(): Observable<CourseModule[]> {
    return this.http.get<ApiResponse<CourseModule[]>>(API_ENDPOINTS.modules).pipe(
      map((res) => res.data),
      tap((mods) => this.modules.set(mods))
    );
  }

  getModuleBySlug(slug: string): Observable<CourseModule> {
    return this.http
      .get<ApiResponse<CourseModule>>(`${API_ENDPOINTS.modules}/${slug}`)
      .pipe(map((res) => res.data));
  }

  getLessonsByModule(moduleSlug: string): Observable<LessonSummary[]> {
    return this.http
      .get<ApiResponse<LessonSummary[]>>(`${API_ENDPOINTS.lessons}/module/${moduleSlug}`)
      .pipe(map((res) => res.data));
  }

  getLessonBySlug(slug: string): Observable<LessonDetail> {
    return this.http
      .get<ApiResponse<LessonDetail>>(`${API_ENDPOINTS.lessons}/${slug}`)
      .pipe(map((res) => res.data));
  }

  searchLessons(query: string): Observable<LessonSummary[]> {
    return this.http
      .get<ApiResponse<LessonSummary[]>>(`${API_ENDPOINTS.lessons}/search`, { params: { q: query } })
      .pipe(map((res) => res.data));
  }

  getLessonExamples(lessonId: number): Observable<LessonExample[]> {
    return this.http
      .get<ApiResponse<LessonExample[]>>(`${API_ENDPOINTS.lessons}/${lessonId}/examples`)
      .pipe(map((res) => res.data));
  }

  executeCode(sourceCode: string, standardInput = '', lessonId?: number): Observable<CodeExecutionResponse> {
    return this.http
      .post<ApiResponse<CodeExecutionResponse>>(API_ENDPOINTS.codeExecute, {
        sourceCode,
        standardInput,
        lessonId: lessonId ?? null,
      })
      .pipe(map((res) => res.data));
  }

  getAllExercises(): Observable<PracticeExercise[]> {
    return this.http
      .get<ApiResponse<PracticeExercise[]>>(API_ENDPOINTS.exercises)
      .pipe(map((res) => res.data));
  }

  getExercisesByLesson(lessonId: number): Observable<PracticeExercise[]> {
    return this.http
      .get<ApiResponse<PracticeExercise[]>>(`${API_ENDPOINTS.lessons}/${lessonId}/exercises`)
      .pipe(map((res) => res.data));
  }

  submitExercise(exerciseId: number, sourceCode: string, standardInput = ''): Observable<ExerciseSubmitResult> {
    return this.http
      .post<ApiResponse<ExerciseSubmitResult>>(`${API_ENDPOINTS.exercises}/${exerciseId}/submit`, {
        sourceCode,
        standardInput,
      })
      .pipe(map((res) => res.data));
  }

  getQuizByLesson(lessonId: number): Observable<QuizQuestion[]> {
    return this.http
      .get<ApiResponse<QuizQuestion[]>>(`${API_ENDPOINTS.lessons}/${lessonId}/quiz`)
      .pipe(map((res) => res.data));
  }

  submitQuiz(lessonId: number, answers: { questionId: number; selectedOptionId: number }[]): Observable<QuizSubmitResult> {
    return this.http
      .post<ApiResponse<QuizSubmitResult>>(API_ENDPOINTS.quizSubmit, { lessonId, answers })
      .pipe(map((res) => res.data));
  }

  getProgress(): Observable<OverallProgress> {
    return this.http.get<ApiResponse<OverallProgress>>(API_ENDPOINTS.progress).pipe(
      map((res) => res.data),
      tap((p) => this.overallProgress.set(p))
    );
  }

  saveProgress(lessonId: number, status: ProgressStatus, timeSpentMinutes = 10): Observable<LessonProgress> {
    return this.http
      .post<ApiResponse<LessonProgress>>(API_ENDPOINTS.progress, {
        lessonId,
        status,
        timeSpentMinutes,
      })
      .pipe(
        map((res) => res.data),
        tap(() => {
          this.getModules().subscribe();
          this.getProgress().subscribe();
        })
      );
  }
}
