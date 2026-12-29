import { Component, OnInit, inject, signal } from '@angular/core';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { LessonSummary, QuizQuestion, QuizSubmitResult } from '../../core/Models/academy.models';

@Component({
  selector: 'app-quizzes',
  standalone: true,
  templateUrl: './quizzes.component.html',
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
