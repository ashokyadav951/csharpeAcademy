import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { CourseModule, LessonExample } from '../../core/Models/academy.models';

@Component({
  selector: 'app-examples',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './examples.component.html',
})
export class ExamplesComponent implements OnInit {
  private readonly api = inject(AcademyApiService);
  private readonly router = inject(Router);

  readonly loading = signal(true);
  readonly modules = signal<CourseModule[]>([]);
  readonly selectedModuleSlug = signal('');
  readonly search = signal('');
  readonly loadedExamples = signal<(LessonExample & { lessonTitle: string; lessonSlug: string })[]>([]);

  readonly publishedModules = computed(() => this.modules().filter((m) => m.isPublished));
  readonly totalPublishedExamples = computed(() =>
    this.publishedModules().reduce((acc, m) => acc + m.lessons.reduce((s, l) => s + l.exampleCount, 0), 0)
  );

  readonly filteredExamples = computed(() => {
    const q = this.search().trim().toLowerCase();
    if (!q) return this.loadedExamples();
    return this.loadedExamples().filter(
      (e) =>
        e.title.toLowerCase().includes(q) ||
        e.lessonTitle.toLowerCase().includes(q) ||
        e.category.toLowerCase().includes(q)
    );
  });

  ngOnInit(): void {
    this.api.getModules().subscribe({
      next: (mods) => {
        this.modules.set(mods);
        const first = mods.find((m) => m.isPublished);
        if (first) this.selectModule(first.slug);
        else this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }

  selectModule(slug: string): void {
    this.selectedModuleSlug.set(slug);
    const mod = this.publishedModules().find((m) => m.slug === slug);
    if (!mod) return;
    this.loading.set(true);
    const results: (LessonExample & { lessonTitle: string; lessonSlug: string })[] = [];
    let pending = mod.lessons.length;
    if (pending === 0) {
      this.loadedExamples.set([]);
      this.loading.set(false);
      return;
    }
    for (const lesson of mod.lessons) {
      this.api.getLessonExamples(lesson.id).subscribe({
        next: (exs) => {
          for (const ex of exs) {
            results.push({ ...ex, lessonTitle: lesson.title, lessonSlug: lesson.slug });
          }
          if (--pending === 0) {
            this.loadedExamples.set(results);
            this.loading.set(false);
          }
        },
        error: () => {
          if (--pending === 0) {
            this.loadedExamples.set(results);
            this.loading.set(false);
          }
        },
      });
    }
  }

  tryInPlayground(code: string): void {
    this.api.pendingPlaygroundCode.set(code);
    this.router.navigate(['/playground']);
  }
}
