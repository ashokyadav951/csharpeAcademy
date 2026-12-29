import { Injectable, computed, signal } from '@angular/core';
import {
  PlaygroundLevelId,
  PlaygroundLevelProgress,
  PlaygroundLevelStatus,
  ProgressState,
  QuizAttemptRecord,
} from '../models/js-academy.models';

const STORAGE_KEY = 'dev_academy_js_progress_v1';
const LEGACY_KEY = 'jsa_progress_v1';
const LEVEL_ORDER: PlaygroundLevelId[] = ['basic', 'intermediate', 'advanced'];

const DEFAULT_STATE: ProgressState = {
  completedLessons: [],
  completedExercises: [],
  quizAttempts: {},
  savedSnippets: {},
  playgroundProjects: {},
  totalRuns: 0,
  streakDays: 1,
};

@Injectable({ providedIn: 'root' })
export class JsProgressService {
  private readonly state = signal<ProgressState>(this.load());

  readonly completedLessons = computed(() => this.state().completedLessons);
  readonly completedExercises = computed(() => this.state().completedExercises);
  readonly quizAttempts = computed(() => this.state().quizAttempts);
  readonly totalRuns = computed(() => this.state().totalRuns);
  readonly streakDays = computed(() => this.state().streakDays);
  readonly lastVisitedLessonSlug = computed(() => this.state().lastVisitedLessonSlug);
  readonly playgroundProjects = computed(() => this.state().playgroundProjects ?? {});

  readonly avgQuizScore = computed(() => {
    const attempts = Object.values(this.state().quizAttempts);
    if (!attempts.length) return 0;
    const sum = attempts.reduce((acc, a) => acc + a.percentage, 0);
    return Math.round(sum / attempts.length);
  });

  isLessonCompleted(slug: string): boolean {
    return this.state().completedLessons.includes(slug);
  }

  isExerciseCompleted(id: string): boolean {
    return this.state().completedExercises.includes(id);
  }

  getQuizAttempt(lessonSlug: string): QuizAttemptRecord | undefined {
    return this.state().quizAttempts[lessonSlug];
  }

  getSavedSnippet(key: string): string | undefined {
    return this.state().savedSnippets[key];
  }

  markLessonVisited(slug: string): void {
    this.update((prev) => ({
      ...prev,
      lastVisitedLessonSlug: slug,
      ...this.computeStreak(prev),
    }));
  }

  toggleLessonComplete(slug: string): boolean {
    let nowCompleted = false;
    this.update((prev) => {
      const exists = prev.completedLessons.includes(slug);
      nowCompleted = !exists;
      const completedLessons = exists
        ? prev.completedLessons.filter((s) => s !== slug)
        : [...prev.completedLessons, slug];
      return { ...prev, completedLessons, ...this.computeStreak(prev) };
    });
    return nowCompleted;
  }

  markExerciseComplete(id: string): void {
    this.update((prev) => {
      if (prev.completedExercises.includes(id)) return prev;
      return {
        ...prev,
        completedExercises: [...prev.completedExercises, id],
        ...this.computeStreak(prev),
      };
    });
  }

  recordQuizAttempt(attempt: QuizAttemptRecord): void {
    this.update((prev) => ({
      ...prev,
      quizAttempts: {
        ...prev.quizAttempts,
        [attempt.lessonSlug]: attempt,
      },
      ...this.computeStreak(prev),
    }));
  }

  recordRun(): void {
    this.update((prev) => ({
      ...prev,
      totalRuns: prev.totalRuns + 1,
      ...this.computeStreak(prev),
    }));
  }

  saveSnippet(key: string, code: string): void {
    this.update((prev) => ({
      ...prev,
      savedSnippets: {
        ...prev.savedSnippets,
        [key]: code,
      },
    }));
  }

  getPlaygroundLevelProgress(
    projectId: string,
    levelId: PlaygroundLevelId
  ): PlaygroundLevelProgress | undefined {
    return this.state().playgroundProjects?.[`${projectId}:${levelId}`];
  }

  isPlaygroundLevelUnlocked(projectId: string, levelId: PlaygroundLevelId): boolean {
    if (levelId === 'basic') return true;
    const prevLevel: PlaygroundLevelId = levelId === 'intermediate' ? 'basic' : 'intermediate';
    return this.getPlaygroundLevelProgress(projectId, prevLevel)?.status === 'completed';
  }

  getPlaygroundLevelStatus(
    projectId: string,
    levelId: PlaygroundLevelId
  ): PlaygroundLevelStatus {
    if (!this.isPlaygroundLevelUnlocked(projectId, levelId)) return 'locked';
    const rec = this.getPlaygroundLevelProgress(projectId, levelId);
    if (!rec) return 'available';
    return rec.status;
  }

  getProjectStats(projectId: string): {
    completed: number;
    total: number;
    pct: number;
    nextLevelId: PlaygroundLevelId;
  } {
    const completed = LEVEL_ORDER.filter(
      (lvl) => this.getPlaygroundLevelProgress(projectId, lvl)?.status === 'completed'
    ).length;
    const nextLevelId =
      LEVEL_ORDER.find(
        (lvl) => this.getPlaygroundLevelProgress(projectId, lvl)?.status !== 'completed'
      ) ?? 'basic';
    return {
      completed,
      total: LEVEL_ORDER.length,
      pct: Math.round((completed / LEVEL_ORDER.length) * 100),
      nextLevelId,
    };
  }

  markPlaygroundLevelStarted(
    projectId: string,
    levelId: PlaygroundLevelId,
    incrementRun = false
  ): void {
    if (!this.isPlaygroundLevelUnlocked(projectId, levelId)) return;
    const key = `${projectId}:${levelId}`;
    const now = new Date().toISOString();
    this.update((prev) => {
      const existing = prev.playgroundProjects?.[key];
      const nextStatus: PlaygroundLevelProgress['status'] =
        existing?.status === 'completed' ? 'completed' : 'in_progress';
      const updated: PlaygroundLevelProgress = {
        ...existing,
        status: nextStatus,
        startedAt: existing?.startedAt ?? now,
        runs: (existing?.runs ?? 0) + (incrementRun ? 1 : 0),
      };
      return {
        ...prev,
        playgroundProjects: { ...(prev.playgroundProjects ?? {}), [key]: updated },
        ...this.computeStreak(prev),
      };
    });
  }

  markPlaygroundLevelCompleted(projectId: string, levelId: PlaygroundLevelId): void {
    if (!this.isPlaygroundLevelUnlocked(projectId, levelId)) return;
    const key = `${projectId}:${levelId}`;
    const now = new Date().toISOString();
    this.update((prev) => {
      const existing = prev.playgroundProjects?.[key];
      const updated: PlaygroundLevelProgress = {
        ...existing,
        status: 'completed',
        startedAt: existing?.startedAt ?? now,
        completedAt: existing?.completedAt ?? now,
      };
      return {
        ...prev,
        playgroundProjects: { ...(prev.playgroundProjects ?? {}), [key]: updated },
        ...this.computeStreak(prev),
      };
    });
  }

  recordPlaygroundHint(projectId: string, levelId: PlaygroundLevelId, count: number): void {
    if (!this.isPlaygroundLevelUnlocked(projectId, levelId)) return;
    const key = `${projectId}:${levelId}`;
    this.update((prev) => {
      const existing = prev.playgroundProjects?.[key];
      const updated: PlaygroundLevelProgress = {
        status: existing?.status ?? 'in_progress',
        startedAt: existing?.startedAt ?? new Date().toISOString(),
        ...existing,
        hintsRevealed: Math.max(existing?.hintsRevealed ?? 0, count),
      };
      return {
        ...prev,
        playgroundProjects: { ...(prev.playgroundProjects ?? {}), [key]: updated },
      };
    });
  }

  recordPlaygroundSolutionViewed(projectId: string, levelId: PlaygroundLevelId): void {
    if (!this.isPlaygroundLevelUnlocked(projectId, levelId)) return;
    const key = `${projectId}:${levelId}`;
    this.update((prev) => {
      const existing = prev.playgroundProjects?.[key];
      const updated: PlaygroundLevelProgress = {
        status: existing?.status ?? 'in_progress',
        startedAt: existing?.startedAt ?? new Date().toISOString(),
        ...existing,
        solutionViewed: true,
      };
      return {
        ...prev,
        playgroundProjects: { ...(prev.playgroundProjects ?? {}), [key]: updated },
      };
    });
  }

  exportBackupJson(): string {
    return JSON.stringify(this.state(), null, 2);
  }

  importBackupJson(raw: string): boolean {
    try {
      const parsed = JSON.parse(raw) as Partial<ProgressState>;
      if (!parsed || !Array.isArray(parsed.completedLessons)) return false;
      const merged: ProgressState = {
        completedLessons: parsed.completedLessons ?? [],
        completedExercises: Array.isArray(parsed.completedExercises) ? parsed.completedExercises : [],
        quizAttempts: parsed.quizAttempts ?? {},
        savedSnippets: parsed.savedSnippets ?? {},
        playgroundProjects:
          parsed.playgroundProjects && typeof parsed.playgroundProjects === 'object'
            ? parsed.playgroundProjects
            : {},
        totalRuns: typeof parsed.totalRuns === 'number' ? parsed.totalRuns : 0,
        streakDays: typeof parsed.streakDays === 'number' ? parsed.streakDays : 1,
        lastVisitedLessonSlug: parsed.lastVisitedLessonSlug,
        lastActiveDate: parsed.lastActiveDate,
      };
      this.state.set(merged);
      this.save(merged);
      return true;
    } catch {
      return false;
    }
  }

  resetAll(): void {
    this.state.set({ ...DEFAULT_STATE });
    this.save({ ...DEFAULT_STATE });
  }

  private computeStreak(prev: ProgressState): { streakDays: number; lastActiveDate: string } {
    const today = new Date().toISOString().slice(0, 10);
    if (prev.lastActiveDate === today) {
      return { streakDays: prev.streakDays || 1, lastActiveDate: today };
    }
    if (!prev.lastActiveDate) {
      return { streakDays: 1, lastActiveDate: today };
    }
    const diffDays = Math.round(
      (new Date(today).getTime() - new Date(prev.lastActiveDate).getTime()) / 86400000
    );
    return {
      streakDays: diffDays === 1 ? (prev.streakDays || 1) + 1 : 1,
      lastActiveDate: today,
    };
  }

  private update(fn: (prev: ProgressState) => ProgressState): void {
    const next = fn(this.state());
    this.state.set(next);
    this.save(next);
  }

  private load(): ProgressState {
    try {
      const raw = localStorage.getItem(STORAGE_KEY) ?? localStorage.getItem(LEGACY_KEY);
      if (!raw) return { ...DEFAULT_STATE };
      const parsed = JSON.parse(raw) as Partial<ProgressState>;
      return {
        ...DEFAULT_STATE,
        ...parsed,
        completedLessons: Array.isArray(parsed.completedLessons) ? parsed.completedLessons : [],
        completedExercises: Array.isArray(parsed.completedExercises) ? parsed.completedExercises : [],
        quizAttempts: parsed.quizAttempts ?? {},
        savedSnippets: parsed.savedSnippets ?? {},
        playgroundProjects:
          parsed.playgroundProjects && typeof parsed.playgroundProjects === 'object'
            ? parsed.playgroundProjects
            : {},
      };
    } catch {
      return { ...DEFAULT_STATE };
    }
  }

  private save(next: ProgressState): void {
    try {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(next));
    } catch {
      // Ignore storage errors
    }
  }
}
