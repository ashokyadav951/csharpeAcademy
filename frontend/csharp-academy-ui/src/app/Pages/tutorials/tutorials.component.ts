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
  templateUrl: './tutorials.component.html',
  styles: [
    `
      .nav-link:hover,
      .toc-link.active-toc {
        color: var(--csa-brand) !important;
      }
      .toc-link {
        border-left: 2px solid transparent;
        padding-left: 0.45rem !important;
        transition: color 0.12s ease, border-color 0.12s ease;
      }
      .toc-link.active-toc {
        border-left-color: var(--csa-brand);
        font-weight: 600;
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
  readonly loadError = signal<string | null>(null);
  readonly sidebarCollapsed = signal(false);
  private currentSlug = 'introduction-to-csharp-syntax';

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

  readonly activeSection = signal<string>('sec-objectives');

  readonly tocItems = computed(() => {
    const l = this.lesson();
    if (!l) return [];
    const items = [
      { id: 'sec-objectives', label: 'Learning Objectives' },
      { id: 'sec-what-why', label: 'What & Why' },
      { id: 'sec-hinglish', label: 'Hinglish Explanation' },
      { id: 'sec-definition', label: 'Technical Definition' },
      { id: 'sec-syntax', label: 'Syntax' },
      { id: 'sec-example', label: 'Basic Example' },
      { id: 'sec-internal', label: 'Internals' },
      { id: 'sec-try-it', label: 'Try It Yourself' },
      { id: 'sec-real-world', label: 'Real-World Examples' },
      { id: 'sec-aspnet', label: 'ASP.NET Core Usage' },
      { id: 'sec-mistakes', label: 'Common Mistakes' },
      { id: 'sec-practices', label: 'Best Practices' },
    ];
    if (l.exercises.length > 0) items.push({ id: 'sec-exercises', label: 'Practice Exercise' });
    if (this.quizQuestions().length > 0) items.push({ id: 'sec-quiz', label: 'Quiz' });
    items.push({ id: 'sec-summary', label: 'Summary' });
    return items;
  });

  private readonly flatPublishedLessons = computed(() =>
    this.modules()
      .filter((m) => m.isPublished)
      .sort((a, b) => a.orderIndex - b.orderIndex)
      .flatMap((m) => [...m.lessons].sort((a, b) => a.orderIndex - b.orderIndex))
  );

  readonly prevLessonLink = computed(() => {
    const l = this.lesson();
    if (!l) return null;
    if (l.previousLesson) return l.previousLesson;
    const all = this.flatPublishedLessons();
    const idx = all.findIndex((item) => item.slug === l.slug);
    return idx > 0 ? all[idx - 1] : null;
  });

  readonly nextLessonLink = computed(() => {
    const l = this.lesson();
    if (!l) return null;
    if (l.nextLesson) return l.nextLesson;
    const all = this.flatPublishedLessons();
    const idx = all.findIndex((item) => item.slug === l.slug);
    return idx >= 0 && idx < all.length - 1 ? all[idx + 1] : null;
  });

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
      this.closeMobileDrawer();
      this.loadLesson(slug);
    });

    this.route.fragment.subscribe((frag) => {
      if (frag) {
        this.activeSection.set(frag);
        setTimeout(() => document.getElementById(frag)?.scrollIntoView({ behavior: 'smooth', block: 'start' }), 150);
      } else {
        this.activeSection.set('sec-objectives');
      }
    });
  }

  scrollToSection(sectionId: string, event: Event): void {
    event.preventDefault();
    const l = this.lesson();
    if (!l) return;
    this.activeSection.set(sectionId);
    this.router.navigate(['/tutorials', l.slug], { fragment: sectionId, replaceUrl: true });
    document.getElementById(sectionId)?.scrollIntoView({ behavior: 'smooth', block: 'start' });
  }

  closeMobileDrawer(): void {
    const el = document.getElementById('csaCurriculumDrawer');
    const bs = (window as unknown as { bootstrap?: { Offcanvas?: { getInstance: (e: Element) => { hide: () => void } | null } } }).bootstrap;
    bs?.Offcanvas?.getInstance(el as Element)?.hide();
  }

  retryLoad(): void {
    this.loadLesson(this.currentSlug);
  }

  private loadLesson(slug: string): void {
    this.currentSlug = slug;
    this.loading.set(true);
    this.loadError.set(null);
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
          next: (qs) => {
            this.quizQuestions.set(qs);
            const frag = this.route.snapshot.fragment;
            if (frag) {
              this.activeSection.set(frag);
              setTimeout(() => document.getElementById(frag)?.scrollIntoView({ behavior: 'smooth', block: 'start' }), 120);
            }
          },
          error: () => this.quizQuestions.set([]),
        });
      },
      error: () => {
        this.lesson.set(null);
        this.loadError.set('ASP.NET Core API (http://localhost:5080) se lesson fetch karne mein error ya timeout aaya.');
        this.loading.set(false);
      },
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
