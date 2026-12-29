import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { CourseModule, LessonSummary, QuizQuestion, QuizSubmitResult } from '../../core/Models/academy.models';

@Component({
  selector: 'app-quizzes',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './quizzes.component.html',
  styles: [
    `
      .csa-list-pane {
        max-height: calc(100vh - 250px);
        overflow-y: auto;
        scrollbar-width: thin;
      }
      .csa-quiz-item.active {
        background-color: var(--csa-brand) !important;
        border-color: var(--csa-brand) !important;
        color: #fff !important;
      }
    `,
  ],
})
export class QuizzesComponent implements OnInit {
  private readonly api = inject(AcademyApiService);
  private readonly route = inject(ActivatedRoute);

  readonly modules = signal<CourseModule[]>([]);
  readonly selectedModuleCode = signal('ALL');
  readonly searchQuery = signal('');
  readonly selectedLesson = signal<LessonSummary | null>(null);
  readonly questions = signal<QuizQuestion[]>([]);
  readonly answers = signal<Record<number, number>>({});
  readonly result = signal<QuizSubmitResult | null>(null);

  readonly publishedModules = computed(() => this.modules().filter((m) => m.isPublished));

  readonly filteredLessons = computed(() => {
    const modCode = this.selectedModuleCode();
    const q = this.searchQuery().trim().toLowerCase();

    return this.publishedModules()
      .filter((m) => modCode === 'ALL' || m.moduleCode === modCode)
      .flatMap((m) =>
        m.lessons
          .filter((l) => !q || l.title.toLowerCase().includes(q) || m.title.toLowerCase().includes(q))
          .map((l) => ({ ...l, moduleCode: m.moduleCode }))
      );
  });

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      const modParam = params.get('module');
      this.selectedModuleCode.set(modParam ? modParam : 'ALL');
      this.syncSelectionAfterFilter();
    });

    this.api.getModules().subscribe({
      next: (mods) => {
        this.modules.set(mods);
        const modParam = this.route.snapshot.queryParamMap.get('module');
        if (modParam && mods.some((m) => m.moduleCode === modParam)) {
          this.selectedModuleCode.set(modParam);
        }
        this.syncSelectionAfterFilter();
      },
    });
  }

  onFilterChange(): void {
    this.syncSelectionAfterFilter();
  }

  onSelectById(idValue: string | number): void {
    const lesson = this.filteredLessons().find((l) => l.id === Number(idValue));
    if (lesson) this.selectLesson(lesson);
  }

  private syncSelectionAfterFilter(): void {
    const list = this.filteredLessons();
    if (list.length > 0 && !list.some((l) => l.id === this.selectedLesson()?.id)) {
      this.selectLesson(list[0]);
    }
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
