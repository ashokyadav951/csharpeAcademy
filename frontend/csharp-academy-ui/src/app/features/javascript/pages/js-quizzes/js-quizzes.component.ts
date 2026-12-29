import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { JsCurriculumService } from '../../services/js-curriculum.service';
import { JsProgressService } from '../../services/js-progress.service';
import { LessonData } from '../../models/js-academy.models';

@Component({
  selector: 'app-js-quizzes',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './js-quizzes.component.html',
  styleUrl: './js-quizzes.component.scss',
})
export class JsQuizzesComponent implements OnInit {
  readonly curriculum = inject(JsCurriculumService);
  readonly progress = inject(JsProgressService);
  private readonly route = inject(ActivatedRoute);

  readonly loading = signal(true);
  readonly lessons = signal<LessonData[]>([]);
  readonly selectedModule = signal('ALL');
  readonly searchQuery = signal('');
  readonly activeSlug = signal('');

  readonly answers = signal<Record<string, number>>({});
  readonly submitted = signal(false);
  readonly scoreSummary = signal<{ score: number; total: number; pct: number } | null>(null);

  readonly moduleCodes = computed(() => Array.from(new Set(this.lessons().map((l) => l.moduleCode))));

  readonly filtered = computed(() => {
    const mod = this.selectedModule();
    const q = this.searchQuery().trim().toLowerCase();
    return this.lessons().filter((l) => {
      if (mod !== 'ALL' && l.moduleCode !== mod) return false;
      if (q && !l.title.toLowerCase().includes(q) && !l.moduleTitle.toLowerCase().includes(q)) return false;
      return true;
    });
  });

  readonly activeLesson = computed<LessonData | null>(
    () => this.filtered().find((l) => l.slug === this.activeSlug()) ?? this.filtered()[0] ?? null
  );

  async ngOnInit(): Promise<void> {
    const mods = await this.curriculum.loadAllPublishedModules();
    const all: LessonData[] = [];
    for (const mod of mods) {
      all.push(...mod.lessons);
    }
    this.lessons.set(all);

    const modParam = this.route.snapshot.queryParamMap.get('module');
    if (modParam) {
      this.selectedModule.set(modParam.toUpperCase());
    }
    const first = this.filtered()[0] ?? all[0];
    if (first) this.selectLesson(first);
    this.loading.set(false);
  }

  selectLesson(lesson: LessonData): void {
    this.activeSlug.set(lesson.slug);
    const saved = this.progress.getQuizAttempt(lesson.slug);
    if (saved) {
      this.answers.set({ ...saved.answers });
      this.scoreSummary.set({ score: saved.score, total: saved.total, pct: saved.percentage });
      this.submitted.set(true);
    } else {
      this.answers.set({});
      this.scoreSummary.set(null);
      this.submitted.set(false);
    }
  }

  pickOption(qId: string, idx: number): void {
    if (this.submitted()) return;
    this.answers.update((m) => ({ ...m, [qId]: idx }));
  }

  submit(): void {
    const l = this.activeLesson();
    if (!l) return;
    let score = 0;
    const ans = this.answers();
    for (const q of l.quizzes) {
      if (ans[q.id] === q.correctIndex) score++;
    }
    const total = l.quizzes.length;
    const pct = total ? Math.round((score / total) * 100) : 0;
    this.scoreSummary.set({ score, total, pct });
    this.submitted.set(true);
    this.progress.recordQuizAttempt({
      lessonSlug: l.slug,
      score,
      total,
      percentage: pct,
      answers: ans,
      completedAt: new Date().toISOString(),
    });
  }

  retake(): void {
    this.answers.set({});
    this.scoreSummary.set(null);
    this.submitted.set(false);
  }

  onMobileSelect(slug: string): void {
    const found = this.filtered().find((l) => l.slug === slug);
    if (found) this.selectLesson(found);
  }
}
