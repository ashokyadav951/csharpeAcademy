import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { CourseModule, OverallProgress } from '../../core/Models/academy.models';

@Component({
  selector: 'app-progress',
  standalone: true,
  imports: [RouterLink, DatePipe],
  template: `
    <div class="container-xl py-4">
      <div class="mb-4">
        <h1 class="h4 fw-bold mb-1"><i class="bi bi-graph-up-arrow text-primary me-2"></i>Learning Progress Dashboard</h1>
        <p class="small text-muted mb-0">SQL Server se backed live progress metrics — Angular Signals &amp; <code>computed()</code>.</p>
      </div>

      @if (progress(); as p) {
        <div class="row g-3 mb-4">
          <div class="col-md-3 col-6">
            <div class="csa-card p-3 h-100">
              <div class="small text-muted">Overall Completion</div>
              <div class="display-6 fw-bold text-primary">{{ p.completionPercentage }}%</div>
              <div class="progress mt-2" style="height: 8px;">
                <div class="progress-bar" style="background: var(--csa-brand);" [style.width.%]="p.completionPercentage"></div>
              </div>
            </div>
          </div>
          <div class="col-md-3 col-6">
            <div class="csa-card p-3 h-100">
              <div class="small text-muted">Lessons Completed</div>
              <div class="display-6 fw-bold text-success">{{ p.completedLessons }}</div>
              <div class="small text-muted">out of {{ p.totalPublishedLessons }} published</div>
            </div>
          </div>
          <div class="col-md-3 col-6">
            <div class="csa-card p-3 h-100">
              <div class="small text-muted">Average Quiz Score</div>
              <div class="display-6 fw-bold text-warning">{{ p.averageQuizScore }}%</div>
              <div class="small text-muted">{{ p.quizAttemptsCount }} quiz attempts</div>
            </div>
          </div>
          <div class="col-md-3 col-6">
            <div class="csa-card p-3 h-100">
              <div class="small text-muted">Study Time</div>
              <div class="display-6 fw-bold text-info">{{ studyHours() }}</div>
              <div class="small text-muted">{{ p.codeExecutionsCount }} code runs logged</div>
            </div>
          </div>
        </div>

        <!-- Per-Module Progress Breakdown -->
        @if (moduleStats().length > 0) {
          <div class="csa-card p-3 p-md-4 mb-4">
            <h2 class="h6 fw-bold mb-3"><i class="bi bi-layers text-primary me-2"></i>Progress by Published Module</h2>
            <div class="row g-3">
              @for (ms of moduleStats(); track ms.id) {
                <div class="col-md-6 col-xl-3">
                  <div class="border rounded-3 p-3 h-100" style="border-color: var(--csa-border) !important;">
                    <div class="d-flex justify-content-between align-items-center mb-1">
                      <span class="badge csa-badge-brand">Module {{ ms.moduleCode }}</span>
                      <span class="small fw-semibold">{{ ms.completed }} / {{ ms.total }} ({{ ms.pct }}%)</span>
                    </div>
                    <div class="fw-semibold small mb-2">{{ ms.title }}</div>
                    <div class="progress" style="height: 8px;">
                      <div class="progress-bar bg-success" [style.width.%]="ms.pct"></div>
                    </div>
                  </div>
                </div>
              }
            </div>
          </div>
        }

        <div class="csa-card overflow-hidden">
          <div class="px-3 py-3 border-bottom fw-semibold" style="border-color: var(--csa-border) !important;">
            Lesson Activity History
          </div>
          @if (p.lessons.length === 0) {
            <div class="p-4 text-center text-muted">
              <i class="bi bi-journal-bookmark fs-1 d-block mb-2"></i>
              Abhi koi lesson complete mark nahi kiya gaya hai.
              <div class="mt-2">
                <a routerLink="/tutorials/introduction-to-csharp-syntax" class="btn btn-sm csa-btn-brand">Start First Lesson</a>
              </div>
            </div>
          } @else {
            <div class="table-responsive">
              <table class="table table-hover align-middle mb-0">
                <thead>
                  <tr>
                    <th>Lesson</th>
                    <th>Module</th>
                    <th>Status</th>
                    <th>Time</th>
                    <th>Completed At</th>
                  </tr>
                </thead>
                <tbody>
                  @for (row of p.lessons; track row.lessonId) {
                    <tr>
                      <td>
                        <a [routerLink]="['/tutorials', row.lessonSlug]" class="fw-semibold text-decoration-none">
                          {{ row.lessonTitle }}
                        </a>
                      </td>
                      <td class="small text-muted">{{ row.moduleTitle }}</td>
                      <td>
                        <span class="badge"
                              [class.bg-success]="row.status === 'Completed'"
                              [class.bg-warning]="row.status !== 'Completed'"
                              [class.text-dark]="row.status !== 'Completed'">
                          {{ row.status }}
                        </span>
                      </td>
                      <td class="small">{{ row.timeSpentMinutes }} min</td>
                      <td class="small text-muted">{{ row.completedAt ? (row.completedAt | date: 'medium') : '—' }}</td>
                    </tr>
                  }
                </tbody>
              </table>
            </div>
          }
        </div>
      } @else {
        <div class="text-center py-5">
          <div class="spinner-border text-primary"></div>
        </div>
      }
    </div>
  `,
})
export class ProgressComponent implements OnInit {
  private readonly api = inject(AcademyApiService);
  readonly progress = signal<OverallProgress | null>(null);
  readonly modules = signal<CourseModule[]>([]);

  readonly moduleStats = computed(() =>
    this.modules()
      .filter((m) => m.isPublished)
      .map((m) => {
        const total = m.lessons.length;
        const completed = m.lessons.filter((l) => l.isCompleted).length;
        const pct = total === 0 ? 0 : Math.round((completed * 100) / total);
        return { id: m.id, moduleCode: m.moduleCode, title: m.title, total, completed, pct };
      })
  );

  readonly studyHours = computed(() => {
    const mins = this.progress()?.totalTimeSpentMinutes ?? 0;
    if (mins < 60) return `${mins}m`;
    return `${(mins / 60).toFixed(1)}h`;
  });

  ngOnInit(): void {
    this.api.getProgress().subscribe({
      next: (p) => this.progress.set(p),
      error: () => {},
    });
    this.api.getModules().subscribe({
      next: (mods) => this.modules.set(mods),
      error: () => {},
    });
  }
}
