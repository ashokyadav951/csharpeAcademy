import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { JsCurriculumService } from '../../services/js-curriculum.service';
import { JsProgressService } from '../../services/js-progress.service';
import { CatalogModuleSummary, TrackId } from '../../models/js-academy.models';

export interface RoadmapStage {
  id: TrackId;
  title: string;
  subtitle: string;
  icon: string;
}

@Component({
  selector: 'app-js-roadmap',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './js-roadmap.component.html',
  styleUrl: './js-roadmap.component.scss',
})
export class JsRoadmapComponent implements OnInit {
  readonly curriculum = inject(JsCurriculumService);
  readonly progress = inject(JsProgressService);

  ngOnInit(): void {
    this.curriculum.ensureCatalog().catch(() => {});
  }

  readonly stages: RoadmapStage[] = [
    { id: 'beginner', title: 'Stage 1 — Beginner Foundations', subtitle: 'Core JS syntax, data types, loops, functions, strings & arrays', icon: 'bi-flag-fill' },
    { id: 'intermediate', title: 'Stage 2 — Intermediate Web & Async', subtitle: 'Closures, prototypes, DOM, timers, Promises, fetch & Web APIs', icon: 'bi-layers-fill' },
    { id: 'advanced', title: 'Stage 3 — Advanced Internals & Perf', subtitle: 'Event loop internals, memory, OOP patterns, debounce & throttle', icon: 'bi-cpu-fill' },
    { id: 'professional', title: 'Stage 4 — Professional Engineering', subtitle: 'Architecture, security, polyfills, tooling, testing & capstone', icon: 'bi-rocket-takeoff-fill' },
  ];

  readonly trackFilter = signal<'all' | TrackId>('all');

  readonly visibleStages = computed(() => {
    const tf = this.trackFilter();
    return this.stages.filter((s) => tf === 'all' || s.id === tf);
  });

  modulesForStage(stageId: TrackId): CatalogModuleSummary[] {
    return this.curriculum.modules().filter((m) => m.track === stageId);
  }

  completedInModule(modId: string): number {
    const mod = this.curriculum.modules().find((m) => m.id === modId);
    if (!mod) return 0;
    return mod.lessons.filter((l) => this.progress.isLessonCompleted(l.slug)).length;
  }

  modulePct(mod: CatalogModuleSummary): number {
    if (!mod.publishedLessonCount) return 0;
    return Math.round((this.completedInModule(mod.id) / mod.publishedLessonCount) * 100);
  }

  overallPct(): number {
    const total = this.curriculum.totalPublishedLessons();
    if (!total) return 0;
    return Math.round((this.progress.completedLessons().length / total) * 100);
  }
}
