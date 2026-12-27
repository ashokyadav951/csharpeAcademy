import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import {
  CodeExecutionResponse,
  ExerciseSubmitResult,
  LessonDetail,
  QuizQuestion,
  QuizSubmitResult,
} from '../../core/Models/academy.models';
import { ProgressStatus } from '../../core/Enums/academy.enums';
import { MonacoEditorComponent } from '../../shared/components/monaco-editor/monaco-editor.component';
import { OutputConsoleComponent } from '../../shared/components/output-console/output-console.component';
import { AcademySidebarComponent } from '../../shared/components/academy-sidebar/academy-sidebar.component';
import { SimpleMarkdownPipe } from '../../shared/pipes/simple-markdown.pipe';

@Component({
  selector: 'app-tutorials',
  standalone: true,
  imports: [RouterLink, MonacoEditorComponent, OutputConsoleComponent, AcademySidebarComponent, SimpleMarkdownPipe],
  template: `
    <div class="container-fluid px-2 px-lg-3 py-3">
      <div class="row g-3">
        <!-- LEFT SIDEBAR: Hierarchical W3Schools-style C# Navigation -->
        @if (!sidebarCollapsed()) {
          <aside class="col-lg-3 col-xl-2 csa-sidebar-col"
                 style="position: sticky; top: calc(var(--csa-navbar-height) + 12px); height: calc(100vh - var(--csa-navbar-height) - 24px);">
            <app-academy-sidebar (collapseRequested)="sidebarCollapsed.set(true)" />
          </aside>
        }

        <!-- MAIN LESSON CONTENT -->
        <section [class]="sidebarCollapsed() ? 'col-lg-9 col-xl-10' : 'col-lg-9 col-xl-7'">
          @if (sidebarCollapsed()) {
            <button type="button" class="btn btn-sm btn-outline-secondary mb-2" (click)="sidebarCollapsed.set(false)">
              <i class="bi bi-layout-sidebar me-1"></i> Show Topics
            </button>
          }

          @if (loading()) {
            <div class="csa-card p-5 text-center">
              <div class="spinner-border text-primary"></div>
              <p class="small text-muted mt-2 mb-0">Loading lesson content from SQL Server...</p>
            </div>
          } @else if (lesson(); as l) {
            <article class="csa-card p-3 p-md-4 p-lg-5">
              <!-- Header -->
              <div class="d-flex flex-wrap align-items-center justify-content-between gap-2 mb-2">
                <div class="d-flex flex-wrap align-items-center gap-2">
                  <span class="badge csa-badge-brand">{{ l.moduleTitle }}</span>
                  <span class="badge bg-info-subtle text-info">{{ l.difficultyLevel }}</span>
                  <span class="small text-muted"><i class="bi bi-clock me-1"></i>{{ l.estimatedMinutes }} min read</span>
                </div>
                <button type="button"
                        class="btn btn-sm rounded-pill px-3"
                        [class.btn-success]="isCurrentCompleted()"
                        [class.btn-outline-success]="!isCurrentCompleted()"
                        (click)="markComplete(l)">
                  <i class="bi me-1" [class.bi-check-circle-fill]="isCurrentCompleted()" [class.bi-check-circle]="!isCurrentCompleted()"></i>
                  {{ isCurrentCompleted() ? 'Completed' : 'Mark Complete' }}
                </button>
              </div>

              <h1 class="h2 fw-bold mb-2">{{ l.orderIndex }}. {{ l.title }}</h1>
              <p class="lead text-muted fs-6 mb-4">{{ l.shortSummary }}</p>

              <!-- 1. Learning Objectives -->
              <section id="sec-objectives" class="csa-section-anchor mb-4 p-3 rounded-3"
                       style="background: var(--csa-brand-soft); border-left: 4px solid var(--csa-brand);">
                <h2 class="h6 fw-bold mb-2"><i class="bi bi-bullseye me-1"></i>Learning Objectives</h2>
                <ul class="mb-0 small ps-3">
                  @for (obj of l.learningObjectives; track obj) {
                    <li class="mb-1">{{ obj }}</li>
                  }
                </ul>
              </section>

              <!-- 2. What & Why -->
              <section id="sec-what-why" class="csa-section-anchor mb-4">
                <h2 class="h5 fw-bold mb-2">What is this concept?</h2>
                <div class="mb-3" [innerHTML]="l.whatIsConcept | simpleMarkdown"></div>
                <h3 class="h6 fw-bold mb-1">Why do we need it?</h3>
                <div [innerHTML]="l.whyWeNeedIt | simpleMarkdown"></div>
              </section>

              <!-- 3. Hinglish Explanation -->
              <section id="sec-hinglish" class="csa-section-anchor mb-4 p-3 rounded-3 border"
                       style="background: var(--csa-surface-subtle); border-color: var(--csa-border) !important;">
                <span class="badge bg-warning-subtle text-warning-emphasis mb-2">
                  <i class="bi bi-chat-heart-fill me-1"></i>Beginner-Friendly Hinglish Explanation
                </span>
                <div [innerHTML]="l.hinglishExplanation | simpleMarkdown"></div>
              </section>

              <!-- 4. English Technical Definition -->
              <section id="sec-definition" class="csa-section-anchor mb-4">
                <h2 class="h5 fw-bold mb-2">Technical Definition (English)</h2>
                <blockquote class="border-start border-4 ps-3 text-muted fst-italic mb-0"
                            style="border-color: var(--csa-accent) !important;">
                  {{ l.englishTechnicalDefinition }}
                </blockquote>
              </section>

              <!-- 5. Syntax -->
              <section id="sec-syntax" class="csa-section-anchor mb-4">
                <h2 class="h5 fw-bold mb-2">Syntax</h2>
                <pre class="csa-code-block"><code>{{ l.syntaxCode }}</code></pre>
              </section>

              <!-- 6. Basic Example + Line-by-line + Output -->
              <section id="sec-example" class="csa-section-anchor mb-4">
                <div class="d-flex align-items-center justify-content-between mb-2">
                  <h2 class="h5 fw-bold mb-0">Basic Code Example</h2>
                  <button type="button" class="btn btn-sm btn-outline-primary" (click)="openInPlayground(l.basicExampleCode)">
                    <i class="bi bi-box-arrow-up-right me-1"></i>Open in Playground
                  </button>
                </div>
                <pre class="csa-code-block mb-3"><code>{{ l.basicExampleCode }}</code></pre>

                @if (l.lineByLineExplanation.length > 0) {
                  <h3 class="h6 fw-bold mb-2">Line-by-Line Explanation</h3>
                  <div class="table-responsive mb-3">
                    <table class="table table-sm table-bordered align-middle mb-0">
                      <tbody>
                        @for (row of l.lineByLineExplanation; track row.line) {
                          <tr>
                            <td class="font-mono small text-nowrap" style="width: 35%; color: var(--csa-brand);">{{ row.line }}</td>
                            <td class="small">{{ row.explanation }}</td>
                          </tr>
                        }
                      </tbody>
                    </table>
                  </div>
                }

                <div class="small fw-semibold text-muted mb-1">Expected Output:</div>
                <div class="csa-output-box">{{ l.expectedOutput }}</div>
              </section>

              <!-- 7. How It Works Internally -->
              <section id="sec-internal" class="csa-section-anchor mb-4">
                <h2 class="h5 fw-bold mb-2"><i class="bi bi-cpu me-1 text-primary"></i>How It Works Internally</h2>
                <div [innerHTML]="l.howItWorksInternally | simpleMarkdown"></div>
              </section>

              <!-- 8. Try It Yourself (Embedded Monaco Editor!) -->
              <section id="sec-try-it" class="csa-section-anchor mb-4">
                <div class="d-flex flex-wrap align-items-center justify-content-between gap-2 mb-2">
                  <h2 class="h5 fw-bold mb-0"><i class="bi bi-play-circle-fill text-success me-1"></i>Try It Yourself</h2>
                  <div class="d-flex gap-2">
                    <button type="button" class="btn btn-sm btn-outline-secondary" (click)="resetEditor(l.starterPlaygroundCode)">
                      <i class="bi bi-arrow-counterclockwise me-1"></i>Reset
                    </button>
                    <button type="button" class="btn btn-sm btn-outline-secondary" (click)="copyText(editorCode())">
                      <i class="bi bi-clipboard me-1"></i>Copy
                    </button>
                    <button type="button" class="btn btn-sm csa-btn-brand px-3" [disabled]="running()" (click)="runEditorCode(l.id)">
                      @if (running()) {
                        <span class="spinner-border spinner-border-sm me-1"></span>Running...
                      } @else {
                        <i class="bi bi-play-fill me-1"></i>Run Code
                      }
                    </button>
                  </div>
                </div>
                <app-monaco-editor
                  [value]="editorCode()"
                  language="csharp"
                  height="260px"
                  (valueChange)="editorCode.set($event)"
                  (runShortcut)="runEditorCode(l.id)" />
                <div class="mt-2">
                  <app-output-console [result]="execResult()" [loading]="running()" />
                </div>
              </section>

              <!-- 9. Real-World Examples -->
              <section id="sec-real-world" class="csa-section-anchor mb-4">
                <h2 class="h5 fw-bold mb-3">Real-World Examples ({{ l.examples.length }})</h2>
                <div class="d-flex flex-column gap-3">
                  @for (ex of l.examples; track ex.id) {
                    <div class="border rounded-3 p-3" style="border-color: var(--csa-border) !important;">
                      <div class="d-flex flex-wrap align-items-center justify-content-between gap-2 mb-1">
                        <div>
                          <span class="badge csa-badge-brand me-2">{{ ex.category }}</span>
                          @if (ex.isProductionStyle) {
                            <span class="badge bg-success-subtle text-success me-2">Production Style</span>
                          } @else {
                            <span class="badge bg-secondary-subtle text-secondary me-2">Beginner Example</span>
                          }
                          <strong class="small">{{ ex.title }}</strong>
                        </div>
                        <button type="button" class="btn btn-sm btn-outline-primary py-0 px-2" (click)="loadIntoEditor(ex.code)">
                          Try This Code
                        </button>
                      </div>
                      <p class="small text-muted mb-2">{{ ex.descriptionHinglish }}</p>
                      <pre class="csa-code-block mb-2"><code>{{ ex.code }}</code></pre>
                      <div class="csa-output-box small">{{ ex.expectedOutput }}</div>
                    </div>
                  }
                </div>
              </section>

              <!-- 10. ASP.NET Core Usage -->
              <section id="sec-aspnet" class="csa-section-anchor mb-4">
                <h2 class="h5 fw-bold mb-2"><i class="bi bi-server text-primary me-1"></i>How It Is Used in ASP.NET Core</h2>
                <div class="mb-2" [innerHTML]="l.aspNetCoreUsage | simpleMarkdown"></div>
                <pre class="csa-code-block"><code>{{ l.aspNetCoreCodeExample }}</code></pre>
              </section>

              <!-- 11. Common Mistakes -->
              <section id="sec-mistakes" class="csa-section-anchor mb-4">
                <h2 class="h5 fw-bold mb-3"><i class="bi bi-exclamation-octagon text-danger me-1"></i>Common Mistakes</h2>
                <div class="d-flex flex-column gap-3">
                  @for (m of l.commonMistakes; track m.title) {
                    <div class="border border-danger-subtle rounded-3 p-3">
                      <div class="fw-bold small text-danger mb-2">{{ m.title }}</div>
                      <div class="row g-2 mb-2">
                        <div class="col-md-6">
                          <div class="small fw-semibold text-danger mb-1">Wrong Code</div>
                          <pre class="csa-code-block small"><code>{{ m.wrongCode }}</code></pre>
                        </div>
                        <div class="col-md-6">
                          <div class="small fw-semibold text-success mb-1">Fixed Code</div>
                          <pre class="csa-code-block small"><code>{{ m.fixCode }}</code></pre>
                        </div>
                      </div>
                      <div class="small text-muted" [innerHTML]="m.explanation | simpleMarkdown"></div>
                    </div>
                  }
                </div>
              </section>

              <!-- 12. Best Practices -->
              <section id="sec-practices" class="csa-section-anchor mb-4">
                <h2 class="h5 fw-bold mb-2"><i class="bi bi-check2-all text-success me-1"></i>Best Practices</h2>
                <ul class="small ps-3 mb-0">
                  @for (bp of l.bestPractices; track bp) {
                    <li class="mb-1" [innerHTML]="bp | simpleMarkdown"></li>
                  }
                </ul>
              </section>

              <!-- 13. Inline Practice Exercises -->
              @if (l.exercises.length > 0) {
                <section id="sec-exercises" class="csa-section-anchor mb-4">
                  <h2 class="h5 fw-bold mb-3"><i class="bi bi-pencil-square text-primary me-1"></i>Practice Exercise</h2>
                  @for (ex of l.exercises; track ex.id) {
                    <div class="border rounded-3 p-3" style="border-color: var(--csa-border) !important;">
                      <div class="d-flex justify-content-between align-items-center mb-2">
                        <strong>{{ ex.title }}</strong>
                        <span class="badge bg-warning-subtle text-warning-emphasis">+{{ ex.points }} pts</span>
                      </div>
                      <div class="small mb-3" [innerHTML]="ex.problemStatementHinglish | simpleMarkdown"></div>
                      <app-monaco-editor
                        [value]="exerciseCode()"
                        language="csharp"
                        height="200px"
                        (valueChange)="exerciseCode.set($event)" />
                      <div class="d-flex flex-wrap gap-2 mt-2">
                        <button type="button" class="btn btn-sm csa-btn-brand" [disabled]="checkingExercise()" (click)="submitExercise(ex.id)">
                          {{ checkingExercise() ? 'Checking...' : 'Check Solution' }}
                        </button>
                        <button type="button" class="btn btn-sm btn-outline-secondary" (click)="showHint.set(!showHint())">
                          <i class="bi bi-lightbulb me-1"></i>{{ showHint() ? 'Hide Hint' : 'Show Hint' }}
                        </button>
                      </div>
                      @if (showHint()) {
                        <div class="alert alert-info py-2 px-3 small mt-2 mb-0" [innerHTML]="ex.hintHinglish | simpleMarkdown"></div>
                      }
                      @if (exerciseResult(); as er) {
                        <div class="alert py-2 px-3 small mt-2 mb-0"
                             [class.alert-success]="er.passed"
                             [class.alert-warning]="!er.passed">
                          <strong>{{ er.passed ? 'Passed!' : 'Not Yet:' }}</strong> {{ er.feedbackHinglish }}
                        </div>
                      }
                    </div>
                  }
                </section>
              }

              <!-- 14. Inline Quick Quiz -->
              @if (quizQuestions().length > 0) {
                <section id="sec-quiz" class="csa-section-anchor mb-4">
                  <h2 class="h5 fw-bold mb-3"><i class="bi bi-ui-checks-grid text-primary me-1"></i>Lesson Quiz</h2>
                  <div class="border rounded-3 p-3" style="border-color: var(--csa-border) !important;">
                    @for (q of quizQuestions(); track q.id; let qi = $index) {
                      <div class="mb-3 pb-3 border-bottom" style="border-color: var(--csa-border) !important;">
                        <div class="fw-semibold small mb-2">Q{{ qi + 1 }}. {{ q.questionText }}</div>
                        @if (q.codeSnippet) {
                          <pre class="csa-code-block small mb-2"><code>{{ q.codeSnippet }}</code></pre>
                        }
                        @for (opt of q.options; track opt.id) {
                          <div class="form-check small mb-1">
                            <input class="form-check-input"
                                   type="radio"
                                   [name]="'q-' + q.id"
                                   [id]="'opt-' + opt.id"
                                   [checked]="selectedAnswers()[q.id] === opt.id"
                                   (change)="selectAnswer(q.id, opt.id)" />
                            <label class="form-check-label" [for]="'opt-' + opt.id">{{ opt.optionText }}</label>
                          </div>
                        }
                        @if (quizResult(); as qr) {
                          @if (getQuestionFeedback(qr, q.id); as fb) {
                            <div class="small mt-1 px-2 py-1 rounded-2"
                                 [class.bg-success-subtle]="fb.isCorrect"
                                 [class.text-success]="fb.isCorrect"
                                 [class.bg-danger-subtle]="!fb.isCorrect"
                                 [class.text-danger]="!fb.isCorrect">
                              {{ fb.isCorrect ? 'Sahi!' : 'Galat!' }} {{ fb.explanationHinglish }}
                            </div>
                          }
                        }
                      </div>
                    }
                    <button type="button" class="btn btn-sm csa-btn-brand" (click)="submitQuiz(l.id)">
                      Submit Quiz
                    </button>
                    @if (quizResult(); as qr) {
                      <div class="alert mt-3 mb-0 py-2 px-3 small"
                           [class.alert-success]="qr.passed"
                           [class.alert-warning]="!qr.passed">
                        <strong>Score: {{ qr.correctAnswers }}/{{ qr.totalQuestions }} ({{ qr.scorePercentage }}%)</strong> — {{ qr.messageHinglish }}
                      </div>
                    }
                  </div>
                </section>
              }

              <!-- 15. Summary -->
              <section id="sec-summary" class="csa-section-anchor mb-4 p-3 rounded-3"
                       style="background: var(--csa-surface-subtle); border: 1px solid var(--csa-border);">
                <h2 class="h6 fw-bold mb-1">Summary</h2>
                <p class="small mb-0">{{ l.summary }}</p>
              </section>

              <!-- Previous / Next Navigation -->
              <nav class="d-flex flex-wrap justify-content-between gap-2 pt-3 border-top" style="border-color: var(--csa-border) !important;">
                @if (l.previousLesson; as prev) {
                  <a [routerLink]="['/tutorials', prev.slug]" class="btn btn-outline-secondary">
                    <i class="bi bi-arrow-left me-1"></i>{{ prev.title }}
                  </a>
                } @else {
                  <span></span>
                }
                @if (l.nextLesson; as next) {
                  <a [routerLink]="['/tutorials', next.slug]" class="btn csa-btn-brand">
                    {{ next.title }} <i class="bi bi-arrow-right ms-1"></i>
                  </a>
                }
              </nav>
            </article>
          }
        </section>

        <!-- RIGHT PANEL: Table of Contents & Quick Notes -->
        <aside class="d-none d-xl-block col-xl-3 csa-sidebar-col"
               style="position: sticky; top: calc(var(--csa-navbar-height) + 12px); height: calc(100vh - var(--csa-navbar-height) - 24px); overflow-y: auto;">
          @if (lesson(); as l) {
            <div class="csa-card p-3 mb-3">
              <div class="small fw-bold text-uppercase text-muted mb-2">On This Page</div>
              <nav class="nav flex-column small gap-1">
                <a class="nav-link p-1 text-muted" href="#sec-objectives">Learning Objectives</a>
                <a class="nav-link p-1 text-muted" href="#sec-what-why">What &amp; Why</a>
                <a class="nav-link p-1 text-muted" href="#sec-hinglish">Hinglish Explanation</a>
                <a class="nav-link p-1 text-muted" href="#sec-syntax">Syntax</a>
                <a class="nav-link p-1 text-muted" href="#sec-example">Basic Example</a>
                <a class="nav-link p-1 text-muted" href="#sec-internal">Internals</a>
                <a class="nav-link p-1 text-muted" href="#sec-try-it">Try It Yourself</a>
                <a class="nav-link p-1 text-muted" href="#sec-real-world">Real-World Examples</a>
                <a class="nav-link p-1 text-muted" href="#sec-aspnet">ASP.NET Core Usage</a>
                <a class="nav-link p-1 text-muted" href="#sec-mistakes">Common Mistakes</a>
                <a class="nav-link p-1 text-muted" href="#sec-exercises">Practice Exercise</a>
                <a class="nav-link p-1 text-muted" href="#sec-quiz">Quiz</a>
              </nav>
            </div>

            <div class="csa-card p-3">
              <div class="small fw-bold text-uppercase text-muted mb-2">
                <i class="bi bi-sticky me-1 text-warning"></i>Quick Notes
              </div>
              <ul class="small ps-3 mb-0 text-muted">
                @for (note of l.quickNotes; track note) {
                  <li class="mb-2" [innerHTML]="note | simpleMarkdown"></li>
                }
              </ul>
            </div>
          }
        </aside>
      </div>
    </div>
  `,
  styles: [
    `
      .nav-link:hover {
        color: var(--csa-brand) !important;
      }
    `,
  ],
})
export class TutorialsComponent implements OnInit {
  private readonly api = inject(AcademyApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly modules = this.api.modules;
  readonly lesson = signal<LessonDetail | null>(null);
  readonly loading = signal(true);
  readonly sidebarCollapsed = signal(false);

  // Inline Playground State
  readonly editorCode = signal('');
  readonly execResult = signal<CodeExecutionResponse | null>(null);
  readonly running = signal(false);

  // Exercise State
  readonly exerciseCode = signal('');
  readonly checkingExercise = signal(false);
  readonly exerciseResult = signal<ExerciseSubmitResult | null>(null);
  readonly showHint = signal(false);

  // Quiz State
  readonly quizQuestions = signal<QuizQuestion[]>([]);
  readonly selectedAnswers = signal<Record<number, number>>({});
  readonly quizResult = signal<QuizSubmitResult | null>(null);

  readonly isCurrentCompleted = computed(() => {
    const current = this.lesson();
    if (!current) return false;
    return this.modules()
      .flatMap((m) => m.lessons)
      .some((l) => l.id === current.id && l.isCompleted);
  });

  ngOnInit(): void {
    this.api.getModules().subscribe();

    this.route.paramMap.subscribe((params) => {
      const slug = params.get('slug') ?? 'introduction-to-csharp-syntax';
      this.loadLesson(slug);
    });
  }

  private loadLesson(slug: string): void {
    this.loading.set(true);
    this.execResult.set(null);
    this.exerciseResult.set(null);
    this.quizResult.set(null);
    this.selectedAnswers.set({});
    this.showHint.set(false);

    this.api.getLessonBySlug(slug).subscribe({
      next: (data) => {
        this.lesson.set(data);
        this.editorCode.set(data.starterPlaygroundCode || data.basicExampleCode);
        this.exerciseCode.set(data.exercises[0]?.starterCode ?? '');
        this.loading.set(false);

        this.api.getQuizByLesson(data.id).subscribe({
          next: (qs) => this.quizQuestions.set(qs),
          error: () => this.quizQuestions.set([]),
        });
      },
      error: () => this.loading.set(false),
    });
  }

  runEditorCode(lessonId: number): void {
    this.running.set(true);
    this.api.executeCode(this.editorCode(), '', lessonId).subscribe({
      next: (res) => {
        this.execResult.set(res);
        this.running.set(false);
      },
      error: () => this.running.set(false),
    });
  }

  resetEditor(code: string): void {
    this.editorCode.set(code);
    this.execResult.set(null);
  }

  loadIntoEditor(code: string): void {
    this.editorCode.set(code);
    this.execResult.set(null);
    document.getElementById('sec-try-it')?.scrollIntoView({ behavior: 'smooth' });
  }

  openInPlayground(code: string): void {
    this.api.pendingPlaygroundCode.set(code);
    this.router.navigate(['/playground']);
  }

  copyText(text: string): void {
    navigator.clipboard.writeText(text);
  }

  submitExercise(exerciseId: number): void {
    this.checkingExercise.set(true);
    this.api.submitExercise(exerciseId, this.exerciseCode()).subscribe({
      next: (res) => {
        this.exerciseResult.set(res);
        this.checkingExercise.set(false);
      },
      error: () => this.checkingExercise.set(false),
    });
  }

  selectAnswer(questionId: number, optionId: number): void {
    this.selectedAnswers.update((curr) => ({ ...curr, [questionId]: optionId }));
  }

  submitQuiz(lessonId: number): void {
    const answers = Object.entries(this.selectedAnswers()).map(([qId, optId]) => ({
      questionId: Number(qId),
      selectedOptionId: Number(optId),
    }));
    if (answers.length === 0) return;

    this.api.submitQuiz(lessonId, answers).subscribe({
      next: (res) => this.quizResult.set(res),
    });
  }

  getQuestionFeedback(result: QuizSubmitResult, qId: number) {
    return result.questionResults.find((r) => r.questionId === qId);
  }

  markComplete(l: LessonDetail): void {
    this.api.saveProgress(l.id, ProgressStatus.Completed, l.estimatedMinutes).subscribe();
  }
}
