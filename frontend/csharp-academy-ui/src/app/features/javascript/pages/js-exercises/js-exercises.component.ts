import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { JsCurriculumService } from '../../services/js-curriculum.service';
import { JsProgressService } from '../../services/js-progress.service';
import { JsSandboxService } from '../../services/js-sandbox.service';
import { JsMultiTestGraderService } from '../../services/js-multi-test-grader.service';
import { ExerciseItem, MultiTestGradeResult } from '../../models/js-academy.models';
import { JsMarkdownPipe } from '../../pipes/js-markdown.pipe';
import { JsPlaygroundRunnerComponent } from '../../components/js-playground-runner/js-playground-runner.component';
import { JsTestResultsComponent } from '../../components/js-test-results/js-test-results.component';

interface FlatExercise extends ExerciseItem {
  moduleCode: string;
  moduleTitle: string;
  lessonSlug: string;
  lessonTitle: string;
}

@Component({
  selector: 'app-js-exercises',
  standalone: true,
  imports: [FormsModule, RouterLink, JsMarkdownPipe, JsPlaygroundRunnerComponent, JsTestResultsComponent],
  templateUrl: './js-exercises.component.html',
  styleUrl: './js-exercises.component.scss',
})
export class JsExercisesComponent implements OnInit {
  readonly curriculum = inject(JsCurriculumService);
  readonly progress = inject(JsProgressService);
  private readonly sandbox = inject(JsSandboxService);
  private readonly multiGrader = inject(JsMultiTestGraderService);

  readonly loading = signal(true);
  readonly allExercises = signal<FlatExercise[]>([]);
  readonly selectedModule = signal('ALL');
  readonly searchQuery = signal('');
  readonly activeId = signal<string>('');
  readonly currentCode = signal('');
  readonly checking = signal(false);
  readonly showHint = signal(false);
  readonly showSolution = signal(false);
  readonly result = signal<{ passed: boolean; message: string; output: string } | null>(null);
  readonly multiResult = signal<MultiTestGradeResult | null>(null);

  readonly moduleCodes = computed(() => {
    const set = new Set(this.allExercises().map((e) => e.moduleCode));
    return Array.from(set);
  });

  readonly filtered = computed(() => {
    const mod = this.selectedModule();
    const q = this.searchQuery().trim().toLowerCase();
    return this.allExercises().filter((ex) => {
      if (mod !== 'ALL' && ex.moduleCode !== mod) return false;
      if (
        q &&
        !ex.title.toLowerCase().includes(q) &&
        !ex.lessonTitle.toLowerCase().includes(q) &&
        !ex.prompt.toLowerCase().includes(q)
      ) {
        return false;
      }
      return true;
    });
  });

  readonly activeExercise = computed<FlatExercise | null>(() =>
    this.filtered().find((e) => e.id === this.activeId()) ?? this.filtered()[0] ?? null
  );

  async ngOnInit(): Promise<void> {
    const mods = await this.curriculum.loadAllPublishedModules();
    const flat: FlatExercise[] = [];
    for (const mod of mods) {
      for (const lesson of mod.lessons) {
        for (const ex of lesson.exercises) {
          flat.push({
            ...ex,
            moduleCode: mod.moduleCode,
            moduleTitle: mod.title,
            lessonSlug: lesson.slug,
            lessonTitle: lesson.title,
          });
        }
      }
    }
    this.allExercises.set(flat);
    if (flat.length > 0) {
      this.selectExercise(flat[0]);
    }
    this.loading.set(false);
  }

  selectExercise(ex: FlatExercise): void {
    this.activeId.set(ex.id);
    this.currentCode.set(ex.starterCode);
    this.showHint.set(false);
    this.showSolution.set(false);
    this.result.set(null);
    this.multiResult.set(null);
  }

  onMobilePick(id: string): void {
    const found = this.filtered().find((e) => e.id === id);
    if (found) this.selectExercise(found);
  }

  async verify(): Promise<void> {
    const ex = this.activeExercise();
    if (!ex) return;
    this.checking.set(true);
    const code = this.currentCode() || ex.starterCode;

    if (ex.mode === 'js' && ex.functionName && ex.testCases?.length) {
      const grade = await this.multiGrader.grade({
        code,
        functionName: ex.functionName,
        testCases: ex.testCases,
      });
      if (grade.allPassed) {
        this.progress.markExerciseComplete(ex.id);
      }
      this.multiResult.set(grade);
      this.result.set(null);
      this.checking.set(false);
      return;
    }

    this.multiResult.set(null);
    const res = await this.sandbox.runHeadless({
      code,
      html: ex.starterHtml,
      css: ex.starterCss,
      mode: ex.mode,
    });
    const actual = this.sandbox.normalizeOutput(res.stdoutText);
    const expected = this.sandbox.normalizeOutput(ex.expectedOutput);
    const passed = res.status === 'success' && actual === expected;
    if (passed) {
      this.progress.markExerciseComplete(ex.id);
    }
    this.result.set({
      passed,
      output: res.errorMessage ? `${res.stdoutText}\n${res.errorMessage}`.trim() : res.stdoutText,
      message: passed
        ? `Passed! Output matched exactly (+${ex.points} pts).`
        : 'Output expected se match nahi hua. Console output compare karein.',
    });
    this.checking.set(false);
  }

  step(delta: number): void {
    const list = this.filtered();
    const cur = this.activeExercise();
    if (!cur || !list.length) return;
    const idx = list.findIndex((e) => e.id === cur.id);
    const next = list[idx + delta];
    if (next) this.selectExercise(next);
  }
}
