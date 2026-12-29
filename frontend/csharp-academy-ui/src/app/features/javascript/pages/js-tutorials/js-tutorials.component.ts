import {
  Component,
  ElementRef,
  HostListener,
  OnDestroy,
  OnInit,
  ViewChild,
  computed,
  inject,
  signal,
} from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { JsCurriculumService, FlattenedLessonRef } from '../../services/js-curriculum.service';
import { JsProgressService } from '../../services/js-progress.service';
import { JsSandboxService } from '../../services/js-sandbox.service';
import {
  CatalogModuleSummary,
  ConfidenceMilestone,
  ExerciseItem,
  LessonData,
} from '../../models/js-academy.models';
import { JsMarkdownPipe } from '../../pipes/js-markdown.pipe';
import { JsPlaygroundRunnerComponent } from '../../components/js-playground-runner/js-playground-runner.component';
import { JsVisualDiagramComponent } from '../../components/js-visual-diagram/js-visual-diagram.component';

interface TocItem {
  id: string;
  label: string;
}

const BASE_TOC_ITEMS: TocItem[] = [
  { id: 'sec-what', label: '1. What is it?' },
  { id: 'sec-why', label: '2. Why we need it' },
  { id: 'sec-realworld', label: '3. Real-world use' },
  { id: 'sec-analogy', label: '4. Daily life analogy' },
  { id: 'sec-internal', label: '5. Internal working' },
  { id: 'sec-syntax', label: '6. Basic syntax' },
  { id: 'sec-basic', label: '7. Simple example' },
  { id: 'sec-app', label: '8. Real-world example' },
  { id: 'sec-trace', label: '9. Step-by-step trace' },
  { id: 'sec-output', label: '10. Expected output' },
  { id: 'sec-mistakes', label: '11. Common mistakes' },
  { id: 'sec-best', label: '12. Best practices' },
  { id: 'sec-interview', label: '13. Interview Q&A' },
  { id: 'sec-exercises', label: '14. Practice exercises' },
  { id: 'sec-challenge', label: '15. Mini challenge' },
  { id: 'sec-quiz', label: 'Quiz check' },
];

@Component({
  selector: 'app-js-tutorials',
  standalone: true,
  imports: [RouterLink, JsMarkdownPipe, JsPlaygroundRunnerComponent, JsVisualDiagramComponent],
  templateUrl: './js-tutorials.component.html',
  styleUrl: './js-tutorials.component.scss',
})
export class JsTutorialsComponent implements OnInit, OnDestroy {
  @ViewChild('drawerTrigger') drawerTrigger?: ElementRef<HTMLButtonElement>;
  @ViewChild('drawerCloseBtn') drawerCloseBtn?: ElementRef<HTMLButtonElement>;
  @ViewChild('desktopSidebarScroll') desktopSidebarScroll?: ElementRef<HTMLDivElement>;

  readonly curriculum = inject(JsCurriculumService);
  readonly progress = inject(JsProgressService);
  private readonly sandbox = inject(JsSandboxService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly loading = signal<boolean>(true);
  readonly lesson = signal<LessonData | null>(null);
  readonly moduleSummary = signal<CatalogModuleSummary | null>(null);
  readonly confidenceMilestone = signal<ConfidenceMilestone | null>(null);
  readonly prevLesson = signal<FlattenedLessonRef | null>(null);
  readonly nextLesson = signal<FlattenedLessonRef | null>(null);
  readonly notFound = signal<boolean>(false);

  // Mobile/Tablet drawers, sidebar search & accordion
  readonly drawerOpen = signal<boolean>(false);
  readonly sidebarQuery = signal<string>('');
  readonly activeTocId = signal<string>('sec-what');
  readonly expandedModules = signal<Record<string, boolean>>({});
  readonly copiedBlock = signal<string | null>(null);
  readonly readingProgressPct = signal<number>(0);

  // Exercise inline state (JS + edited HTML/CSS for accurate DOM grading!)
  readonly exerciseCodeMap = signal<Record<string, string>>({});
  readonly exerciseHtmlMap = signal<Record<string, string>>({});
  readonly exerciseCssMap = signal<Record<string, string>>({});
  readonly exerciseStatus = signal<Record<string, { passed: boolean; message: string; output: string }>>({});
  readonly exerciseHintOpen = signal<Record<string, boolean>>({});
  readonly exerciseSolutionOpen = signal<Record<string, boolean>>({});
  readonly checkingExerciseId = signal<string | null>(null);

  // Mini Challenge solution gating (never shown automatically)
  readonly miniChallengeSolutionOpen = signal<boolean>(false);

  // Quiz inline state
  readonly selectedAnswers = signal<Record<string, number>>({});
  readonly quizSubmitted = signal<boolean>(false);
  readonly quizResult = signal<{ score: number; total: number; pct: number } | null>(null);
  readonly quizValidationMsg = signal<string | null>(null);

  readonly isCompleted = computed(() => {
    const l = this.lesson();
    return l ? this.progress.isLessonCompleted(l.slug) : false;
  });

  readonly isFinalLessonInModule = computed(() => {
    const l = this.lesson();
    const mod = this.moduleSummary();
    if (!l || !mod || mod.lessons.length === 0) return false;
    return mod.lessons[mod.lessons.length - 1].slug === l.slug;
  });

  readonly tocItems = computed<TocItem[]>(() => {
    const l = this.lesson();
    const list = [...BASE_TOC_ITEMS];
    if (l && (l.whatCanYouBuildNow || l.nextLessonConnection)) {
      list.push({ id: 'sec-build-next', label: 'What You Can Build' });
    }
    if (this.isFinalLessonInModule() && this.confidenceMilestone()) {
      list.push({ id: 'sec-milestone', label: 'Module Milestone' });
    }
    return list;
  });

  readonly filteredModules = computed<CatalogModuleSummary[]>(() => {
    const q = this.sidebarQuery().trim().toLowerCase();
    const mods = this.curriculum.modules();
    if (!q) return mods;

    const result: CatalogModuleSummary[] = [];
    for (const mod of mods) {
      const modMatches =
        mod.title.toLowerCase().includes(q) || mod.code.toLowerCase().includes(q);
      if (modMatches) {
        result.push(mod);
        continue;
      }
      const matchedLessons = mod.lessons.filter((ref) =>
        ref.title.toLowerCase().includes(q)
      );
      if (matchedLessons.length > 0) {
        result.push({ ...mod, lessons: matchedLessons });
      }
    }
    return result;
  });

  readonly unansweredCount = computed(() => {
    const l = this.lesson();
    if (!l) return 0;
    const answers = this.selectedAnswers();
    return l.quizzes.filter((q) => answers[q.id] === undefined).length;
  });

  readonly runtimeBadgeClass = computed(() => {
    const badge = this.lesson()?.runtimeBadge;
    if (badge === 'Web API') return 'jsa-badge-webapi';
    if (badge === 'Node.js') return 'jsa-badge-node';
    return 'jsa-badge-ecmascript';
  });

  readonly overallCoursePct = computed(() => {
    const total = this.curriculum.totalPublishedLessons();
    if (!total) return 0;
    return Math.round((this.progress.completedLessons().length / total) * 100);
  });

  private paramSub?: Subscription;
  private tocObserver?: IntersectionObserver;
  private copiedTimer?: ReturnType<typeof setTimeout>;
  private navTimer?: ReturnType<typeof setTimeout>;
  private drawerFocusTimer?: ReturnType<typeof setTimeout>;

  isModuleExpanded(modId: string): boolean {
    if (this.sidebarQuery().trim().length > 0) return true;
    return !!this.expandedModules()[modId];
  }

  toggleModule(modId: string): void {
    this.expandedModules.update((m) => ({ ...m, [modId]: !m[modId] }));
  }

  clearSidebarSearch(): void {
    this.sidebarQuery.set('');
  }

  completedInModule(modId: string): number {
    const mod = this.curriculum.modules().find((m) => m.id === modId);
    if (!mod) return 0;
    return mod.lessons.filter((l) => this.progress.isLessonCompleted(l.slug)).length;
  }

  openDrawer(): void {
    this.drawerOpen.set(true);
    if (this.drawerFocusTimer) clearTimeout(this.drawerFocusTimer);
    this.drawerFocusTimer = setTimeout(() => {
      this.drawerCloseBtn?.nativeElement.focus();
    }, 0);
  }

  closeDrawer(restoreFocus = true): void {
    if (!this.drawerOpen()) return;
    this.drawerOpen.set(false);
    if (restoreFocus) {
      if (this.drawerFocusTimer) clearTimeout(this.drawerFocusTimer);
      this.drawerFocusTimer = setTimeout(() => {
        this.drawerTrigger?.nativeElement.focus();
      }, 0);
    }
  }

  copySnippet(key: string, text: string): void {
    navigator.clipboard
      ?.writeText(text)
      .then(() => {
        this.copiedBlock.set(key);
        if (this.copiedTimer) clearTimeout(this.copiedTimer);
        this.copiedTimer = setTimeout(() => {
          if (this.copiedBlock() === key) this.copiedBlock.set(null);
        }, 1500);
      })
      .catch(() => {});
  }

  diffClass(level: string): string {
    if (level === 'Beginner') return 'jsa-diff-beginner';
    if (level === 'Advanced') return 'jsa-diff-advanced';
    return 'jsa-diff-intermediate';
  }

  ngOnInit(): void {
    this.paramSub = this.route.paramMap.subscribe((params) => {
      const slug = params.get('slug') ?? 'what-is-javascript';
      this.loadLesson(slug);
    });
  }

  private async loadLesson(slug: string): Promise<void> {
    this.disconnectTocObserver();
    this.loading.set(true);
    this.notFound.set(false);
    this.drawerOpen.set(false);
    this.quizSubmitted.set(false);
    this.quizResult.set(null);
    this.quizValidationMsg.set(null);
    this.selectedAnswers.set({});
    this.exerciseStatus.set({});
    this.exerciseHintOpen.set({});
    this.exerciseSolutionOpen.set({});
    this.miniChallengeSolutionOpen.set(false);
    this.readingProgressPct.set(0);

    try {
      const data = await this.curriculum.getLessonBySlug(slug);
      if (!data) {
        this.notFound.set(true);
        this.lesson.set(null);
        this.loading.set(false);
        return;
      }

      this.lesson.set(data.lesson);
      this.moduleSummary.set(data.moduleSummary);
      this.confidenceMilestone.set(data.confidenceMilestone ?? null);
      this.prevLesson.set(data.prev);
      this.nextLesson.set(data.next);
      this.progress.markLessonVisited(data.lesson.slug);
      this.expandedModules.update((m) => ({ ...m, [data.moduleSummary.id]: true }));

      // Initialize exercise maps using any persisted drafts so refresh preserves edits
      const codeMap: Record<string, string> = {};
      const htmlMap: Record<string, string> = {};
      const cssMap: Record<string, string> = {};
      for (const ex of data.lesson.exercises) {
        codeMap[ex.id] = this.progress.getSavedSnippet(ex.id) ?? ex.starterCode;
        htmlMap[ex.id] = this.progress.getSavedSnippet(`${ex.id}:html`) ?? ex.starterHtml ?? '';
        cssMap[ex.id] = this.progress.getSavedSnippet(`${ex.id}:css`) ?? ex.starterCss ?? '';
      }
      this.exerciseCodeMap.set(codeMap);
      this.exerciseHtmlMap.set(htmlMap);
      this.exerciseCssMap.set(cssMap);

      // Restore previous quiz attempt if any
      const prevAttempt = this.progress.getQuizAttempt(data.lesson.slug);
      if (prevAttempt) {
        this.selectedAnswers.set({ ...prevAttempt.answers });
        this.quizResult.set({
          score: prevAttempt.score,
          total: prevAttempt.total,
          pct: prevAttempt.percentage,
        });
        this.quizSubmitted.set(true);
      }
      this.activeTocId.set('sec-what');
    } catch {
      this.notFound.set(true);
    } finally {
      this.loading.set(false);
      this.afterLessonRendered();
    }
  }

  private afterLessonRendered(): void {
    if (this.navTimer) clearTimeout(this.navTimer);
    this.navTimer = setTimeout(() => {
      const fragment = this.route.snapshot.fragment;
      if (fragment) {
        const target = document.getElementById(fragment);
        if (target) {
          target.scrollIntoView({ behavior: 'smooth', block: 'start' });
          this.activeTocId.set(fragment);
        } else {
          window.scrollTo({ top: 0, behavior: 'auto' });
        }
      } else {
        window.scrollTo({ top: 0, behavior: 'auto' });
      }

      this.scrollActiveSidebarLinkIntoView();
      this.setupTocObserver();
      this.updateReadingProgress();
    }, 60);
  }

  private scrollActiveSidebarLinkIntoView(): void {
    const container = this.desktopSidebarScroll?.nativeElement;
    if (!container) return;
    const active = container.querySelector('.sidebar-link.active') as HTMLElement | null;
    active?.scrollIntoView({ block: 'nearest' });
  }

  private setupTocObserver(): void {
    this.disconnectTocObserver();
    if (typeof IntersectionObserver === 'undefined') return;

    this.tocObserver = new IntersectionObserver(
      (entries) => {
        const visible = entries
          .filter((e) => e.isIntersecting)
          .sort((a, b) => a.boundingClientRect.top - b.boundingClientRect.top);
        if (visible.length > 0 && visible[0].target.id) {
          this.activeTocId.set(visible[0].target.id);
        }
      },
      {
        rootMargin: '-96px 0px -65% 0px',
        threshold: [0, 0.25],
      }
    );

    for (const item of this.tocItems()) {
      const el = document.getElementById(item.id);
      if (el) this.tocObserver.observe(el);
    }
  }

  private disconnectTocObserver(): void {
    if (this.tocObserver) {
      this.tocObserver.disconnect();
      this.tocObserver = undefined;
    }
  }

  @HostListener('window:scroll')
  updateReadingProgress(): void {
    const doc = document.documentElement;
    const scrollable = doc.scrollHeight - window.innerHeight;
    if (scrollable <= 0) {
      this.readingProgressPct.set(0);
      return;
    }
    const pct = Math.min(100, Math.max(0, Math.round((window.scrollY / scrollable) * 100)));
    this.readingProgressPct.set(pct);
  }

  @HostListener('window:keydown', ['$event'])
  onWindowKeydown(evt: KeyboardEvent): void {
    if (evt.key === 'Escape' && this.drawerOpen()) {
      evt.preventDefault();
      this.closeDrawer(true);
      return;
    }

    if (!evt.altKey || evt.ctrlKey || evt.metaKey || evt.shiftKey) return;
    if (this.isEditableTarget(evt.target)) return;

    if (evt.key === 'ArrowLeft') {
      const prev = this.prevLesson();
      if (prev) {
        evt.preventDefault();
        this.router.navigate(['/learn/javascript/tutorials', prev.slug]);
      }
    } else if (evt.key === 'ArrowRight') {
      const next = this.nextLesson();
      if (next) {
        evt.preventDefault();
        this.router.navigate(['/learn/javascript/tutorials', next.slug]);
      }
    }
  }

  private isEditableTarget(target: EventTarget | null): boolean {
    if (!(target instanceof HTMLElement)) return false;
    const tag = target.tagName;
    if (tag === 'INPUT' || tag === 'TEXTAREA' || tag === 'SELECT') return true;
    if (target.isContentEditable) return true;
    return Boolean(target.closest('.monaco-editor'));
  }

  scrollToSection(id: string): void {
    this.activeTocId.set(id);
    const el = document.getElementById(id);
    if (el) {
      el.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
    this.router.navigate([], { fragment: id, replaceUrl: true });
  }

  onTocSelectChange(id: string): void {
    if (id) this.scrollToSection(id);
  }

  toggleComplete(): void {
    const l = this.lesson();
    if (!l) return;
    this.progress.toggleLessonComplete(l.slug);
  }

  updateExerciseCode(exId: string, code: string): void {
    this.exerciseCodeMap.update((m) => ({ ...m, [exId]: code }));
  }

  updateExerciseHtml(exId: string, html: string): void {
    this.exerciseHtmlMap.update((m) => ({ ...m, [exId]: html }));
  }

  updateExerciseCss(exId: string, css: string): void {
    this.exerciseCssMap.update((m) => ({ ...m, [exId]: css }));
  }

  toggleHint(exId: string): void {
    this.exerciseHintOpen.update((m) => ({ ...m, [exId]: !m[exId] }));
  }

  toggleSolution(exId: string): void {
    this.exerciseSolutionOpen.update((m) => ({ ...m, [exId]: !m[exId] }));
  }

  toggleMiniChallengeSolution(): void {
    this.miniChallengeSolutionOpen.update((v) => !v);
  }

  async verifyExercise(ex: ExerciseItem): Promise<void> {
    this.checkingExerciseId.set(ex.id);
    const code = this.exerciseCodeMap()[ex.id] ?? ex.starterCode;
    const html = this.exerciseHtmlMap()[ex.id] ?? ex.starterHtml;
    const css = this.exerciseCssMap()[ex.id] ?? ex.starterCss;
    const res = await this.sandbox.runHeadless({
      code,
      html,
      css,
      mode: ex.mode,
    });
    const actual = this.sandbox.normalizeOutput(res.stdoutText);
    const expected = this.sandbox.normalizeOutput(ex.expectedOutput);
    const passed = res.status === 'success' && actual === expected;

    if (passed) {
      this.progress.markExerciseComplete(ex.id);
    }

    this.exerciseStatus.update((m) => ({
      ...m,
      [ex.id]: {
        passed,
        output: res.errorMessage ? `${res.stdoutText}\n${res.errorMessage}`.trim() : res.stdoutText,
        message: passed
          ? `Exact match! +${ex.points} pts earned.`
          : res.status === 'timeout'
            ? 'Timeout hua — infinite loop check karein.'
            : res.status === 'error'
              ? 'Code mein error hai — console output check karein.'
              : 'Output expected se match nahi hua. Spelling/spacing check karein.',
      },
    }));
    this.checkingExerciseId.set(null);
  }

  selectQuizOption(qId: string, optionIdx: number): void {
    if (this.quizSubmitted()) return;
    this.selectedAnswers.update((prev) => ({ ...prev, [qId]: optionIdx }));
    if (this.quizValidationMsg()) {
      this.quizValidationMsg.set(null);
    }
  }

  submitQuiz(): void {
    const l = this.lesson();
    if (!l) return;
    const unanswered = this.unansweredCount();
    if (unanswered > 0) {
      this.quizValidationMsg.set(
        `Please answer all questions before submitting (${unanswered} unanswered).`
      );
      return;
    }

    this.quizValidationMsg.set(null);
    let score = 0;
    const answers = this.selectedAnswers();
    for (const q of l.quizzes) {
      if (answers[q.id] === q.correctIndex) score++;
    }
    const total = l.quizzes.length;
    const pct = total ? Math.round((score / total) * 100) : 0;
    this.quizResult.set({ score, total, pct });
    this.quizSubmitted.set(true);
    this.progress.recordQuizAttempt({
      lessonSlug: l.slug,
      score,
      total,
      percentage: pct,
      answers,
      completedAt: new Date().toISOString(),
    });
  }

  retakeQuiz(): void {
    this.selectedAnswers.set({});
    this.quizSubmitted.set(false);
    this.quizResult.set(null);
    this.quizValidationMsg.set(null);
  }

  ngOnDestroy(): void {
    this.paramSub?.unsubscribe();
    this.disconnectTocObserver();
    if (this.copiedTimer) clearTimeout(this.copiedTimer);
    if (this.navTimer) clearTimeout(this.navTimer);
    if (this.drawerFocusTimer) clearTimeout(this.drawerFocusTimer);
  }
}
