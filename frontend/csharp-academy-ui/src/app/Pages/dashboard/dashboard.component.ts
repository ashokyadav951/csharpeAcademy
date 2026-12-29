import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { JsCurriculumService } from '../../features/javascript/services/js-curriculum.service';
import { JsProgressService } from '../../features/javascript/services/js-progress.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './dashboard.component.html',
  styles: [
    `
      .lesson-card {
        transition: transform 0.15s ease, border-color 0.15s ease;
      }
      .lesson-card:hover {
        transform: translateY(-2px);
        border-color: var(--csa-brand);
      }
      .csa-hero-preview {
        overflow-x: auto;
      }
      .csa-hero-pre {
        white-space: pre;
        line-height: 1.55;
        font-size: 0.84rem;
      }
      @media (max-width: 575.98px) {
        .csa-hero-pre {
          font-size: 0.69rem;
        }
      }
    `,
  ],
})
export class DashboardComponent implements OnInit {
  private readonly api = inject(AcademyApiService);
  readonly jsCurriculum = inject(JsCurriculumService);
  readonly jsProgress = inject(JsProgressService);

  readonly modules = this.api.modules;
  readonly progress = this.api.overallProgress;
  readonly loading = signal(this.api.modules().length === 0);
  readonly error = signal<string | null>(null);

  readonly publishedModules = computed(() => this.modules().filter((m) => m.isPublished));
  readonly plannedModules = computed(() => this.modules().filter((m) => !m.isPublished));
  readonly publishedLessonsCount = computed(() =>
    this.modules().reduce((sum, m) => sum + (m.isPublished ? m.lessonCount : 0), 0)
  );

  ngOnInit(): void {
    this.jsCurriculum.ensureCatalog().catch(() => {});
    this.api.getModules().subscribe({
      next: () => {
        this.loading.set(false);
      },
      error: () => {
        this.error.set('ASP.NET Core API (http://localhost:5080) abhi reachable nahi hai. Backend start karke refresh karein.');
        this.loading.set(false);
      },
    });

    this.api.getProgress().subscribe({
      error: () => {},
    });
  }
}
