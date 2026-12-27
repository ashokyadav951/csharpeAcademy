import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { CourseModule, OverallProgress } from '../../core/Models/academy.models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [RouterLink],
  template: `
    <div class="container-xl py-4">
      <!-- Hero Banner -->
      <section class="csa-hero p-4 p-lg-5 mb-4 shadow-sm">
        <div class="row align-items-center g-4">
          <div class="col-lg-8">
            <span class="badge bg-white bg-opacity-25 text-white rounded-pill px-3 py-2 mb-3">
              <i class="bi bi-stars me-1"></i> Beginner to Professional • Hinglish + English
            </span>
            <h1 class="display-5 fw-bold mb-3">Master C# &amp; ASP.NET Core Step-by-Step</h1>
            <p class="lead mb-4 text-white text-opacity-75">
              Read clear Hinglish explanations, inspect real-world enterprise code, edit inside Monaco Editor,
              and compile real C# programs inside an isolated sandbox.
            </p>
            <div class="d-flex flex-wrap gap-2">
              <a routerLink="/tutorials/introduction-to-csharp-syntax" class="btn btn-light btn-lg fw-semibold px-4">
                <i class="bi bi-play-fill me-1"></i> Start Module 01
              </a>
              <a routerLink="/playground" class="btn btn-outline-light btn-lg px-4">
                <i class="bi bi-code-slash me-1"></i> Open Playground
              </a>
            </div>
          </div>
          <div class="col-lg-4">
            <div class="bg-dark bg-opacity-50 rounded-4 p-3 font-mono small border border-light border-opacity-25">
              <div class="text-white-50 mb-2">// Real C# Execution Preview</div>
              <span style="color:#c792ea;">using</span>&nbsp;<span class="text-white">System;</span><br><br>
              <span style="color:#c792ea;">class</span>&nbsp;<span style="color:#ffcb6b;">Program</span><br>
              &#123;<br>
              &nbsp;&nbsp;<span style="color:#c792ea;">static void</span>&nbsp;<span style="color:#82aaff;">Main</span>()<br>
              &nbsp;&nbsp;&#123;<br>
              &nbsp;&nbsp;&nbsp;&nbsp;Console.WriteLine(<span style="color:#c3e88d;">"Hello C#!"</span>);<br>
              &nbsp;&nbsp;&#125;<br>
              &#125;
            </div>
          </div>
        </div>
      </section>

      <!-- Live Stats Cards (Signals + computed) -->
      <div class="row g-3 mb-4">
        <div class="col-6 col-lg-3">
          <div class="csa-card p-3 h-100">
            <div class="text-muted small mb-1"><i class="bi bi-journal-check me-1 text-primary"></i>Published Lessons</div>
            <div class="fs-3 fw-bold">{{ publishedLessonsCount() }}</div>
            <div class="small text-muted">Module 01 complete</div>
          </div>
        </div>
        <div class="col-6 col-lg-3">
          <div class="csa-card p-3 h-100">
            <div class="text-muted small mb-1"><i class="bi bi-check2-circle me-1 text-success"></i>Completed</div>
            <div class="fs-3 fw-bold">{{ progress()?.completedLessons ?? 0 }} / {{ progress()?.totalPublishedLessons ?? publishedLessonsCount() }}</div>
            <div class="progress mt-2" style="height:6px;">
              <div class="progress-bar bg-success" [style.width.%]="progress()?.completionPercentage ?? 0"></div>
            </div>
          </div>
        </div>
        <div class="col-6 col-lg-3">
          <div class="csa-card p-3 h-100">
            <div class="text-muted small mb-1"><i class="bi bi-patch-question me-1 text-warning"></i>Avg Quiz Score</div>
            <div class="fs-3 fw-bold">{{ progress()?.averageQuizScore ?? 0 }}%</div>
            <div class="small text-muted">{{ progress()?.quizAttemptsCount ?? 0 }} attempts</div>
          </div>
        </div>
        <div class="col-6 col-lg-3">
          <div class="csa-card p-3 h-100">
            <div class="text-muted small mb-1"><i class="bi bi-terminal me-1 text-info"></i>Code Runs</div>
            <div class="fs-3 fw-bold">{{ progress()?.codeExecutionsCount ?? 0 }}</div>
            <div class="small text-muted">Isolated runner logs</div>
          </div>
        </div>
      </div>

      @if (error()) {
        <div class="alert alert-warning d-flex align-items-center gap-2">
          <i class="bi bi-exclamation-triangle-fill"></i>
          <span>{{ error() }}</span>
        </div>
      }

      <!-- Published Modules Cards -->
      @for (mod of publishedModules(); track mod.id) {
        <section class="mb-5">
          <div class="d-flex align-items-center justify-content-between mb-3">
            <div>
              <span class="badge csa-badge-brand mb-1">LIVE MODULE • {{ mod.lessonCount }} LESSONS</span>
              <h2 class="h4 fw-bold mb-0">Module {{ mod.moduleCode }}: {{ mod.title }}</h2>
            </div>
            <a [routerLink]="['/tutorials', mod.lessons[0]?.slug ?? 'introduction-to-csharp-syntax']" class="btn btn-sm csa-btn-brand px-3">Start Module {{ mod.moduleCode }}</a>
          </div>
          <div class="row g-3">
            @for (lesson of mod.lessons; track lesson.id) {
              <div class="col-md-6 col-xl-4">
                <a [routerLink]="['/tutorials', lesson.slug]" class="text-decoration-none">
                  <div class="csa-card p-3 h-100 lesson-card">
                    <div class="d-flex align-items-center justify-content-between mb-2">
                      <span class="badge csa-badge-brand">Lesson {{ lesson.orderIndex }}</span>
                      @if (lesson.isCompleted) {
                        <span class="badge bg-success-subtle text-success"><i class="bi bi-check-circle-fill me-1"></i>Done</span>
                      } @else {
                        <span class="small text-muted"><i class="bi bi-clock me-1"></i>{{ lesson.estimatedMinutes }}m</span>
                      }
                    </div>
                    <h3 class="h6 fw-bold mb-1" style="color: var(--csa-text);">{{ lesson.title }}</h3>
                    <p class="small text-muted mb-2">{{ lesson.shortSummary }}</p>
                    <div class="d-flex gap-3 small text-muted mt-auto">
                      <span><i class="bi bi-code-square me-1"></i>{{ lesson.exampleCount }} ex</span>
                      <span><i class="bi bi-pencil-square me-1"></i>{{ lesson.exerciseCount }} task</span>
                      <span><i class="bi bi-ui-checks me-1"></i>{{ lesson.quizCount }} quiz</span>
                    </div>
                  </div>
                </a>
              </div>
            }
          </div>
        </section>
      }

      <!-- Full 19-Module Roadmap -->
      <section>
        <div class="mb-3">
          <h2 class="h4 fw-bold mb-1">Complete C# Learning Roadmap (19 Modules)</h2>
          <p class="text-muted small mb-0">Modules 01–05 fully implemented hain; Modules 06–19 curriculum catalog ke roop mein planned hain.</p>
        </div>

        @if (loading()) {
          <div class="text-center py-5">
            <div class="spinner-border text-primary"></div>
            <p class="small text-muted mt-2">Loading curriculum from SQL Server...</p>
          </div>
        } @else {
          <div class="row g-3">
            @for (m of modules(); track m.id) {
              <div class="col-md-6 col-lg-4">
                <div class="csa-card p-3 h-100 d-flex flex-column" [class.opacity-75]="!m.isPublished">
                  <div class="d-flex align-items-center justify-content-between mb-2">
                    <span class="d-inline-flex align-items-center justify-content-center rounded-3 p-2"
                          style="background: var(--csa-brand-soft); color: var(--csa-brand);">
                      <i class="bi {{ m.iconClass }} fs-5"></i>
                    </span>
                    @if (m.isPublished) {
                      <span class="badge bg-success-subtle text-success">Published</span>
                    } @else {
                      <span class="badge bg-secondary-subtle text-secondary">Coming Soon</span>
                    }
                  </div>
                  <div class="small text-muted fw-semibold">Module {{ m.moduleCode }} • {{ m.difficultyLevel }}</div>
                  <h3 class="h6 fw-bold mb-1">{{ m.title }}</h3>
                  <p class="small text-muted mb-3">{{ m.description }}</p>
                  <div class="mt-auto d-flex align-items-center justify-content-between small">
                    <span class="text-muted"><i class="bi bi-clock me-1"></i>~{{ m.estimatedHours }} hrs</span>
                    @if (m.isPublished) {
                      <a routerLink="/tutorials" class="fw-semibold text-decoration-none" style="color: var(--csa-brand);">
                        Open Module <i class="bi bi-arrow-right"></i>
                      </a>
                    } @else {
                      <span class="text-muted">Planned</span>
                    }
                  </div>
                </div>
              </div>
            }
          </div>
        }
      </section>
    </div>
  `,
  styles: [
    `
      .lesson-card {
        transition: transform 0.15s ease, border-color 0.15s ease;
      }
      .lesson-card:hover {
        transform: translateY(-2px);
        border-color: var(--csa-brand);
      }
    `,
  ],
})
export class DashboardComponent implements OnInit {
  private readonly api = inject(AcademyApiService);

  readonly modules = signal<CourseModule[]>([]);
  readonly progress = signal<OverallProgress | null>(null);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  readonly publishedModules = computed(() => this.modules().filter((m) => m.isPublished));
  readonly publishedLessonsCount = computed(() =>
    this.modules().reduce((sum, m) => sum + (m.isPublished ? m.lessonCount : 0), 0)
  );

  ngOnInit(): void {
    this.api.getModules().subscribe({
      next: (data) => {
        this.modules.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('ASP.NET Core API (http://localhost:5080) abhi reachable nahi hai. Backend start karke refresh karein.');
        this.loading.set(false);
      },
    });

    this.api.getProgress().subscribe({
      next: (p) => this.progress.set(p),
      error: () => {},
    });
  }
}
