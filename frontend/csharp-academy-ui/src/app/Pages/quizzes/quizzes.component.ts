import { Component, OnInit, inject, signal } from '@angular/core';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { LessonSummary, QuizQuestion, QuizSubmitResult } from '../../core/Models/academy.models';

@Component({
  selector: 'app-quizzes',
  standalone: true,
  template: `
    <div class="container-xl py-4">
      <div class="mb-3">
        <h1 class="h4 fw-bold mb-1"><i class="bi bi-patch-question text-primary me-2"></i>C# Interactive Quizzes</h1>
        <p class="small text-muted mb-0">Har published module ke topics par apni understanding check karein instant Hinglish explanations ke saath.</p>
      </div>

      <div class="row g-3">
        <div class="col-lg-4">
          <div class="csa-card p-2">
            <div class="list-group list-group-flush">
              @for (l of lessons(); track l.id) {
                <button type="button"
                        class="list-group-item list-group-item-action border-0 rounded-2 mb-1 text-start d-flex justify-content-between align-items-center"
                        [class.active]="selectedLesson()?.id === l.id"
                        (click)="selectLesson(l)">
                  <span class="small fw-semibold">{{ l.orderIndex }}. {{ l.title }}</span>
                  <span class="badge bg-secondary-subtle text-secondary">{{ l.quizCount }} Q</span>
                </button>
              }
            </div>
          </div>
        </div>

        <div class="col-lg-8">
          @if (selectedLesson(); as l) {
            <div class="csa-card p-4">
              <h2 class="h5 fw-bold mb-3">{{ l.orderIndex }}. {{ l.title }} — Quiz</h2>

              @for (q of questions(); track q.id; let qi = $index) {
                <div class="mb-4 pb-3 border-bottom" style="border-color: var(--csa-border) !important;">
                  <div class="fw-semibold mb-2">Q{{ qi + 1 }}. {{ q.questionText }}</div>
                  @if (q.codeSnippet) {
                    <pre class="csa-code-block small mb-2"><code>{{ q.codeSnippet }}</code></pre>
                  }
                  @for (opt of q.options; track opt.id) {
                    <div class="form-check mb-1">
                      <input class="form-check-input"
                             type="radio"
                             [name]="'quiz-' + q.id"
                             [id]="'qz-opt-' + opt.id"
                             [checked]="answers()[q.id] === opt.id"
                             (change)="choose(q.id, opt.id)" />
                      <label class="form-check-label small" [for]="'qz-opt-' + opt.id">{{ opt.optionText }}</label>
                    </div>
                  }
                  @if (result(); as r) {
                    @if (findResult(r, q.id); as fb) {
                      <div class="small mt-2 px-3 py-2 rounded-2"
                           [class.bg-success-subtle]="fb.isCorrect"
                           [class.text-success]="fb.isCorrect"
                           [class.bg-danger-subtle]="!fb.isCorrect"
                           [class.text-danger]="!fb.isCorrect">
                        <strong>{{ fb.isCorrect ? 'Sahi Answer!' : 'Galat Answer:' }}</strong> {{ fb.explanationHinglish }}
                      </div>
                    }
                  }
                </div>
              }

              <button type="button" class="btn csa-btn-brand px-4" [disabled]="questions().length === 0" (click)="submit()">
                Submit Quiz &amp; Save Score
              </button>

              @if (result(); as r) {
                <div class="alert mt-3 mb-0"
                     [class.alert-success]="r.passed"
                     [class.alert-warning]="!r.passed">
                  <strong>Score: {{ r.correctAnswers }}/{{ r.totalQuestions }} ({{ r.scorePercentage }}%)</strong> — {{ r.messageHinglish }}
                </div>
              }
            </div>
          }
        </div>
      </div>
    </div>
  `,
})
export class QuizzesComponent implements OnInit {
  private readonly api = inject(AcademyApiService);

  readonly lessons = signal<LessonSummary[]>([]);
  readonly selectedLesson = signal<LessonSummary | null>(null);
  readonly questions = signal<QuizQuestion[]>([]);
  readonly answers = signal<Record<number, number>>({});
  readonly result = signal<QuizSubmitResult | null>(null);

  ngOnInit(): void {
    this.api.getModules().subscribe({
      next: (mods) => {
        const allPublishedLessons = mods
          .filter((m) => m.isPublished)
          .flatMap((m) => m.lessons);
        this.lessons.set(allPublishedLessons);
        if (allPublishedLessons.length > 0) this.selectLesson(allPublishedLessons[0]);
      },
    });
  }

  selectLesson(lesson: LessonSummary): void {
    this.selectedLesson.set(lesson);
    this.answers.set({});
    this.result.set(null);
    this.api.getQuizByLesson(lesson.id).subscribe({
      next: (qs) => this.questions.set(qs),
    });
  }

  choose(questionId: number, optionId: number): void {
    this.answers.update((curr) => ({ ...curr, [questionId]: optionId }));
  }

  submit(): void {
    const l = this.selectedLesson();
    if (!l) return;
    const payload = Object.entries(this.answers()).map(([qId, optId]) => ({
      questionId: Number(qId),
      selectedOptionId: Number(optId),
    }));
    if (payload.length === 0) return;

    this.api.submitQuiz(l.id, payload).subscribe({
      next: (res) => this.result.set(res),
    });
  }

  findResult(result: QuizSubmitResult, qId: number) {
    return result.questionResults.find((x) => x.questionId === qId);
  }
}
