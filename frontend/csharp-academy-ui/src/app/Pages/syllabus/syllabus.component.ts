import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { CourseModule } from '../../core/Models/academy.models';

@Component({
  selector: 'app-syllabus',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './syllabus.component.html',
})
export class SyllabusComponent implements OnInit {
  private readonly api = inject(AcademyApiService);
  readonly loading = signal(true);
  readonly modules = signal<CourseModule[]>([]);
  readonly publishedCount = computed(() => this.modules().filter((m) => m.isPublished).length);
  readonly totalLessons = computed(() =>
    this.modules()
      .filter((m) => m.isPublished)
      .reduce((acc, m) => acc + m.lessonCount, 0)
  );

  ngOnInit(): void {
    this.api.getModules().subscribe({
      next: (mods) => {
        this.modules.set(mods);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }
}
