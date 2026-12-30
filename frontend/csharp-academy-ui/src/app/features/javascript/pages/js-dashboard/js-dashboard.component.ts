import { Component, OnInit, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { JsCurriculumService } from '../../services/js-curriculum.service';
import { JsProgressService } from '../../services/js-progress.service';
import { TrackId } from '../../models/js-academy.models';

@Component({
  selector: 'app-js-dashboard',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './js-dashboard.component.html',
  styleUrl: './js-dashboard.component.scss',
})
export class JsDashboardComponent implements OnInit {
  readonly curriculum = inject(JsCurriculumService);
  readonly progress = inject(JsProgressService);

  ngOnInit(): void {
    this.curriculum.ensureCatalog().catch(() => {});
  }

  readonly tracks: { id: TrackId; label: string; subtitle: string }[] = [
    { id: 'beginner', label: 'Track A — Beginner', subtitle: 'M01–M07 • Fundamentals' },
    { id: 'intermediate', label: 'Track B — Intermediate', subtitle: 'M08–M13 • DOM, Closures & Async' },
    { id: 'advanced', label: 'Track C — Advanced', subtitle: 'M14–M16 • Event Loop & Perf' },
    { id: 'professional', label: 'Track D — Professional', subtitle: 'M17–M24 • Architecture, Core Gaps, Networking, Testing & TypeScript' },
  ];

  readonly resumeLesson = computed(() => {
    const lastSlug = this.progress.lastVisitedLessonSlug();
    const list = this.curriculum.publishedLessons();
    if (lastSlug) {
      const found = list.find((l) => l.slug === lastSlug);
      if (found) return found;
    }
    return list[0] ?? null;
  });

  readonly overallPct = computed(() => {
    const total = this.curriculum.totalPublishedLessons();
    if (!total) return 0;
    return Math.round((this.progress.completedLessons().length / total) * 100);
  });

  readonly weakAreas = computed(() => {
    const attempts = Object.values(this.progress.quizAttempts());
    if (!attempts.length) return [];
    const lessonMap = new Map(this.curriculum.publishedLessons().map((l) => [l.slug, l]));
    return attempts
      .filter((a) => a.percentage < 70)
      .sort((a, b) => a.percentage - b.percentage)
      .slice(0, 4)
      .map((a) => {
        const ref = lessonMap.get(a.lessonSlug);
        return {
          slug: a.lessonSlug,
          title: ref?.title ?? a.lessonSlug,
          moduleCode: ref?.moduleCode ?? 'JS',
          percentage: Math.round(a.percentage),
        };
      });
  });

  readonly showcaseProjects = computed(() => {
    const list = this.curriculum.projects();
    const live = list.filter((p) => p.status === 'ready');
    const planned = list.filter((p) => p.status !== 'ready');
    return [...live, ...planned].slice(0, 3);
  });

  modulesByTrack(track: TrackId) {
    return this.curriculum.modules().filter((m) => m.track === track);
  }

  completedInModule(modId: string): number {
    const mod = this.curriculum.modules().find((m) => m.id === modId);
    if (!mod) return 0;
    return mod.lessons.filter((l) => this.progress.isLessonCompleted(l.slug)).length;
  }

  modulePct(modId: string): number {
    const mod = this.curriculum.modules().find((m) => m.id === modId);
    if (!mod || !mod.publishedLessonCount) return 0;
    return Math.round((this.completedInModule(modId) / mod.publishedLessonCount) * 100);
  }

  moduleLessonCount(modId: string): number {
    return this.curriculum.modules().find((m) => m.id === modId)?.publishedLessonCount ?? 0;
  }

  diffClass(level: string): string {
    if (level === 'Beginner') return 'jsa-diff-beginner';
    if (level === 'Advanced') return 'jsa-diff-advanced';
    return 'jsa-diff-intermediate';
  }
}
