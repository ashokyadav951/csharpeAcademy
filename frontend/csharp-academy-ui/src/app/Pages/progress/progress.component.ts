import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { CourseModule, OverallProgress } from '../../core/Models/academy.models';

@Component({
  selector: 'app-progress',
  standalone: true,
  imports: [RouterLink, DatePipe],
  templateUrl: './progress.component.html',
})
export class ProgressComponent implements OnInit {
  private readonly api = inject(AcademyApiService);
  readonly progress = signal<OverallProgress | null>(null);
  readonly modules = signal<CourseModule[]>([]);

  readonly moduleStats = computed(() =>
    this.modules()
      .filter((m) => m.isPublished)
      .map((m) => {
        const total = m.lessons.length;
        const completed = m.lessons.filter((l) => l.isCompleted).length;
        const pct = total === 0 ? 0 : Math.round((completed * 100) / total);
        return { id: m.id, moduleCode: m.moduleCode, title: m.title, total, completed, pct };
      })
  );

  readonly studyHours = computed(() => {
    const mins = this.progress()?.totalTimeSpentMinutes ?? 0;
    if (mins < 60) return `${mins}m`;
    return `${(mins / 60).toFixed(1)}h`;
  });

  ngOnInit(): void {
    this.api.getProgress().subscribe({
      next: (p) => this.progress.set(p),
      error: () => {},
    });
    this.api.getModules().subscribe({
      next: (mods) => this.modules.set(mods),
      error: () => {},
    });
  }
}
