import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { CourseModule, OverallProgress } from '../../core/Models/academy.models';

@Component({
  selector: 'app-exam-prep',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './exam-prep.component.html',
})
export class ExamPrepComponent implements OnInit {
  private readonly api = inject(AcademyApiService);
  readonly modules = signal<CourseModule[]>([]);
  readonly progress = signal<OverallProgress | null>(null);
  readonly publishedModules = computed(() => this.modules().filter((m) => m.isPublished));

  quizTotal(m: CourseModule): number {
    return m.lessons.reduce((s, l) => s + l.quizCount, 0);
  }

  ngOnInit(): void {
    this.api.getModules().subscribe({ next: (m) => this.modules.set(m) });
    this.api.getProgress().subscribe({ next: (p) => this.progress.set(p) });
  }
}
