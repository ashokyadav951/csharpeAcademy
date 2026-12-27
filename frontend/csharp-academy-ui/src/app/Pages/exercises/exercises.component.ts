import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { ExerciseSubmitResult, PracticeExercise } from '../../core/Models/academy.models';
import { MonacoEditorComponent } from '../../shared/components/monaco-editor/monaco-editor.component';
import { OutputConsoleComponent } from '../../shared/components/output-console/output-console.component';
import { SimpleMarkdownPipe } from '../../shared/pipes/simple-markdown.pipe';

@Component({
  selector: 'app-exercises',
  standalone: true,
  imports: [RouterLink, MonacoEditorComponent, OutputConsoleComponent, SimpleMarkdownPipe],
  template: `
    <div class="container-fluid px-3 px-lg-4 py-4">
      <div class="mb-3">
        <h1 class="h4 fw-bold mb-1"><i class="bi bi-pencil-square text-primary me-2"></i>C# Practice Exercises</h1>
        <p class="small text-muted mb-0">Har lesson ke hands-on coding tasks real C# compilation ke saath check karein.</p>
      </div>

      <div class="row g-3">
        <div class="col-lg-4">
          <div class="csa-card p-2">
            <div class="list-group list-group-flush">
              @for (ex of exercises(); track ex.id; let i = $index) {
                <button type="button"
                        class="list-group-item list-group-item-action border-0 rounded-2 mb-1 text-start"
                        [class.active]="selected()?.id === ex.id"
                        (click)="selectExercise(ex)">
                  <div class="d-flex justify-content-between align-items-center">
                    <span class="fw-semibold small">{{ i + 1 }}. {{ ex.title }}</span>
                    <span class="badge bg-warning-subtle text-warning-emphasis">+{{ ex.points }}</span>
                  </div>
                  <div class="small opacity-75">{{ ex.lessonTitle }}</div>
                </button>
              }
            </div>
          </div>
        </div>

        <div class="col-lg-8">
          @if (selected(); as ex) {
            <div class="csa-card p-3 p-md-4">
              <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-2">
                <div>
                  <span class="badge csa-badge-brand me-2">{{ ex.difficultyLevel }}</span>
                  <a [routerLink]="['/tutorials', ex.lessonSlug]" class="small text-decoration-none">{{ ex.lessonTitle }}</a>
                </div>
                <span class="badge bg-warning-subtle text-warning-emphasis">+{{ ex.points }} pts</span>
              </div>
              <h2 class="h5 fw-bold mb-2">{{ ex.title }}</h2>
              <div class="small mb-3" [innerHTML]="ex.problemStatementHinglish | simpleMarkdown"></div>

              <div class="mb-3">
                <div class="small fw-semibold text-muted mb-1">Expected Output:</div>
                <div class="csa-output-box small">{{ ex.expectedOutput }}</div>
              </div>

              <app-monaco-editor
                [value]="code()"
                language="csharp"
                height="280px"
                (valueChange)="code.set($event)"
                (runShortcut)="checkSolution()" />

              <div class="d-flex flex-wrap gap-2 mt-3 mb-3">
                <button type="button" class="btn btn-sm csa-btn-brand px-3" [disabled]="submitting()" (click)="checkSolution()">
                  {{ submitting() ? 'Checking...' : 'Submit & Verify' }}
                </button>
                <button type="button" class="btn btn-sm btn-outline-secondary" (click)="showHint.set(!showHint())">
                  <i class="bi bi-lightbulb me-1"></i>{{ showHint() ? 'Hide Hint' : 'Show Hint' }}
                </button>
                <button type="button" class="btn btn-sm btn-outline-secondary" (click)="code.set(ex.starterCode)">
                  Reset Starter
                </button>
              </div>

              @if (showHint()) {
                <div class="alert alert-info py-2 px-3 small mb-3" [innerHTML]="ex.hintHinglish | simpleMarkdown"></div>
              }

              @if (result(); as r) {
                <div class="alert py-2 px-3 small mb-3"
                     [class.alert-success]="r.passed"
                     [class.alert-warning]="!r.passed">
                  <strong>{{ r.passed ? 'Passed!' : 'Keep Trying:' }}</strong> {{ r.feedbackHinglish }}
                </div>
                <app-output-console [result]="r.execution" [loading]="submitting()" />
              }
            </div>
          }
        </div>
      </div>
    </div>
  `,
})
export class ExercisesComponent implements OnInit {
  private readonly api = inject(AcademyApiService);

  readonly exercises = signal<PracticeExercise[]>([]);
  readonly selected = signal<PracticeExercise | null>(null);
  readonly code = signal('');
  readonly showHint = signal(false);
  readonly submitting = signal(false);
  readonly result = signal<ExerciseSubmitResult | null>(null);

  ngOnInit(): void {
    this.api.getAllExercises().subscribe({
      next: (list) => {
        this.exercises.set(list);
        if (list.length > 0) this.selectExercise(list[0]);
      },
    });
  }

  selectExercise(ex: PracticeExercise): void {
    this.selected.set(ex);
    this.code.set(ex.starterCode);
    this.result.set(null);
    this.showHint.set(false);
  }

  checkSolution(): void {
    const ex = this.selected();
    if (!ex || this.submitting()) return;
    this.submitting.set(true);
    this.api.submitExercise(ex.id, this.code()).subscribe({
      next: (res) => {
        this.result.set(res);
        this.submitting.set(false);
      },
      error: () => this.submitting.set(false),
    });
  }
}
