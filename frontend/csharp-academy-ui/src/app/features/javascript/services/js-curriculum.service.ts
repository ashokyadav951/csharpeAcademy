import { Injectable, computed, signal } from '@angular/core';
import {
  CatalogLessonRef,
  CatalogModuleSummary,
  ConfidenceMilestone,
  CurriculumCatalog,
  LessonData,
  ModuleData,
} from '../models/js-academy.models';

export interface FlattenedLessonRef extends CatalogLessonRef {
  moduleId: string;
  moduleCode: string;
  moduleTitle: string;
  moduleSlug: string;
}

/**
 * Lazy ES-module loaders for curriculum JSON files.
 * Bundled as lazy JS chunks so they load reliably with HTTP 200 on every OS/path
 * (including Windows directories containing '~', which Vite's /@fs/ middleware restricts).
 */
const MODULE_LOADERS: Record<string, () => Promise<{ default: unknown }>> = {
  m01: () => import('../data/modules/m01.json'),
  m02: () => import('../data/modules/m02.json'),
  m03: () => import('../data/modules/m03.json'),
  m04: () => import('../data/modules/m04.json'),
  m05: () => import('../data/modules/m05.json'),
  m06: () => import('../data/modules/m06.json'),
  m07: () => import('../data/modules/m07.json'),
  m08: () => import('../data/modules/m08.json'),
  m09: () => import('../data/modules/m09.json'),
  m10: () => import('../data/modules/m10.json'),
  m11: () => import('../data/modules/m11.json'),
  m12: () => import('../data/modules/m12.json'),
  m13: () => import('../data/modules/m13.json'),
  m14: () => import('../data/modules/m14.json'),
  m15: () => import('../data/modules/m15.json'),
  m16: () => import('../data/modules/m16.json'),
  m17: () => import('../data/modules/m17.json'),
  m18: () => import('../data/modules/m18.json'),
  m19: () => import('../data/modules/m19.json'),
  m20: () => import('../data/modules/m20.json'),
  m21: () => import('../data/modules/m21.json'),
  m22: () => import('../data/modules/m22.json'),
  m23: () => import('../data/modules/m23.json'),
  m24: () => import('../data/modules/m24.json'),
};

@Injectable({ providedIn: 'root' })
export class JsCurriculumService {
  private readonly moduleCache = new Map<string, ModuleData>();
  private catalogPromise?: Promise<CurriculumCatalog>;

  readonly catalog = signal<CurriculumCatalog | null>(null);
  readonly loading = signal<boolean>(false);
  readonly error = signal<string | null>(null);

  readonly modules = computed(() => this.catalog()?.modules ?? []);
  readonly projects = computed(() => this.catalog()?.projects ?? []);

  readonly publishedLessons = computed<FlattenedLessonRef[]>(() => {
    const out: FlattenedLessonRef[] = [];
    for (const mod of this.modules()) {
      for (const lesson of mod.lessons) {
        out.push({
          ...lesson,
          moduleId: mod.id,
          moduleCode: mod.code,
          moduleTitle: mod.title,
          moduleSlug: mod.slug,
        });
      }
    }
    return out;
  });

  readonly publishedModuleCount = computed(
    () => this.modules().filter((m) => m.status === 'published' || m.status === 'preview').length
  );

  readonly totalPublishedLessons = computed(() => this.publishedLessons().length);

  readonly totalPublishedExercises = computed(() =>
    this.publishedLessons().reduce((sum, l) => sum + l.exerciseCount, 0)
  );

  readonly totalPublishedQuizzes = computed(() =>
    this.publishedLessons().reduce((sum, l) => sum + l.quizCount, 0)
  );

  async ensureCatalog(): Promise<CurriculumCatalog> {
    if (this.catalog()) return this.catalog()!;
    if (this.catalogPromise) return this.catalogPromise;

    this.loading.set(true);
    this.error.set(null);

    this.catalogPromise = import('../data/catalog.json')
      .then((mod) => {
        const data = (mod.default ?? mod) as unknown as CurriculumCatalog;
        const computedPlanned = data.modules.reduce((sum, m) => sum + m.plannedLessonCount, 0);
        if (data.totalPlannedLessons !== computedPlanned) {
          console.warn(
            `[JS Curriculum] totalPlannedLessons (${data.totalPlannedLessons}) !== sum of module plannedLessonCount (${computedPlanned})`
          );
        }
        const uniqueProjectIds = new Set(data.projects.map((p) => p.id));
        if (uniqueProjectIds.size !== data.projects.length) {
          console.warn('[JS Curriculum] Duplicate project IDs detected in catalog.json');
        }
        this.catalog.set(data);
        this.loading.set(false);
        return data;
      })
      .catch((err) => {
        this.loading.set(false);
        this.error.set('Curriculum catalog load nahi ho paya. Please refresh.');
        this.catalogPromise = undefined;
        throw err;
      });

    return this.catalogPromise;
  }

  async loadModule(moduleId: string): Promise<ModuleData | null> {
    const cached = this.moduleCache.get(moduleId);
    if (cached) return cached;

    await this.ensureCatalog();
    const summary = this.modules().find((m) => m.id === moduleId);
    if (!summary || summary.lessons.length === 0) return null;

    const loader = MODULE_LOADERS[moduleId];
    if (!loader) return null;

    const mod = await loader();
    const data = (mod.default ?? mod) as unknown as ModuleData;
    this.moduleCache.set(moduleId, data);
    return data;
  }

  async loadAllPublishedModules(): Promise<ModuleData[]> {
    await this.ensureCatalog();
    const ready = this.modules().filter((m) => m.lessons.length > 0);
    const results: ModuleData[] = [];
    for (const mod of ready) {
      const data = await this.loadModule(mod.id);
      if (data) results.push(data);
    }
    return results;
  }

  async getLessonBySlug(slug: string): Promise<{
    lesson: LessonData;
    moduleSummary: CatalogModuleSummary;
    confidenceMilestone?: ConfidenceMilestone;
    prev: FlattenedLessonRef | null;
    next: FlattenedLessonRef | null;
  } | null> {
    await this.ensureCatalog();
    const flat = this.publishedLessons();
    const idx = flat.findIndex((l) => l.slug === slug);
    if (idx === -1) return null;

    const ref = flat[idx];
    const moduleData = await this.loadModule(ref.moduleId);
    const moduleSummary = this.modules().find((m) => m.id === ref.moduleId);
    if (!moduleData || !moduleSummary) return null;

    const lesson = moduleData.lessons.find((l) => l.slug === slug);
    if (!lesson) return null;

    return {
      lesson,
      moduleSummary,
      confidenceMilestone: moduleData.confidenceMilestone,
      prev: idx > 0 ? flat[idx - 1] : null,
      next: idx < flat.length - 1 ? flat[idx + 1] : null,
    };
  }
}
