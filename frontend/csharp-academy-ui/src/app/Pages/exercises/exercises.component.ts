import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { CourseModule, ExerciseSubmitResult, PracticeExercise } from '../../core/Models/academy.models';
import { MonacoEditorComponent } from '../../shared/components/monaco-editor/monaco-editor.component';
import { OutputConsoleComponent } from '../../shared/components/output-console/output-console.component';
import { SimpleMarkdownPipe } from '../../shared/pipes/simple-markdown.pipe';

@Component({
  selector: 'app-exercises',
  standalone: true,
  imports: [FormsModule, RouterLink, MonacoEditorComponent, OutputConsoleComponent, SimpleMarkdownPipe],
  templateUrl: './exercises.component.html',
  styles: [
    `
      .csa-list-pane {
        max-height: calc(100vh - 250px);
        overflow-y: auto;
        scrollbar-width: thin;
      }
      .csa-exercise-item.active {
        background-color: var(--csa-brand) !important;
        border-color: var(--csa-brand) !important;
        color: #fff !important;
      }
    `,
  ],
})
export class ExercisesComponent implements OnInit {
  private readonly api = inject(AcademyApiService);

  readonly modules = signal<CourseModule[]>([]);
  readonly exercises = signal<PracticeExercise[]>([]);
  readonly selectedModuleCode = signal('ALL');
  readonly searchQuery = signal('');
  readonly selected = signal<PracticeExercise | null>(null);
  readonly code = signal('');
  readonly showHint = signal(false);
  readonly submitting = signal(false);
  readonly result = signal<ExerciseSubmitResult | null>(null);

  readonly publishedModules = computed(() => this.modules().filter((m) => m.isPublished));

  private readonly moduleCodeByLessonId = computed(() => {
    const map = new Map<number, string>();
    for (const m of this.publishedModules()) {
      for (const l of m.lessons) {
        map.set(l.id, m.moduleCode);
      }
    }
    return map;
  });

  readonly filteredExercises = computed(() => {
    const modCode = this.selectedModuleCode();
    const q = this.searchQuery().trim().toLowerCase();
    const map = this.moduleCodeByLessonId();

    return this.exercises().filter((ex) => {
      if (modCode !== 'ALL' && map.get(ex.lessonId) !== modCode) return false;
      if (
        q &&
        !ex.title.toLowerCase().includes(q) &&
        !ex.lessonTitle.toLowerCase().includes(q)
      ) {
        return false;
      }
      return true;
    });
  });

  readonly currentIndex = computed(() => {
    const cur = this.selected();
    if (!cur) return -1;
    return this.filteredExercises().findIndex((e) => e.id === cur.id);
  });

  ngOnInit(): void {
    this.api.getModules().subscribe({ next: (mods) => this.modules.set(mods) });
    this.api.getAllExercises().subscribe({
      next: (list) => {
        this.exercises.set(list);
        if (list.length > 0) this.selectExercise(list[0]);
      },
    });
  }

  onFilterChange(): void {
    const list = this.filteredExercises();
    if (list.length > 0 && !list.some((e) => e.id === this.selected()?.id)) {
      this.selectExercise(list[0]);
    }
  }

  onSelectById(idValue: string | number): void {
    const ex = this.filteredExercises().find((e) => e.id === Number(idValue));
    if (ex) this.selectExercise(ex);
  }

  selectExercise(ex: PracticeExercise): void {
    this.selected.set(ex);
    this.code.set(ex.starterCode);
    this.result.set(null);
    this.showHint.set(false);
  }

  goPrev(): void {
    const idx = this.currentIndex();
    if (idx > 0) this.selectExercise(this.filteredExercises()[idx - 1]);
  }

  goNext(): void {
    const idx = this.currentIndex();
    const list = this.filteredExercises();
    if (idx >= 0 && idx < list.length - 1) this.selectExercise(list[idx + 1]);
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
