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
  templateUrl: './exercises.component.html',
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
