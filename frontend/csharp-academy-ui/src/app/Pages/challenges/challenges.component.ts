import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { CourseModule } from '../../core/Models/academy.models';

@Component({
  selector: 'app-challenges',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './challenges.component.html',
})
export class ChallengesComponent implements OnInit {
  private readonly api = inject(AcademyApiService);
  readonly loading = signal(true);
  readonly modules = signal<CourseModule[]>([]);

  readonly challenges = computed(() =>
    this.modules()
      .filter((m) => m.isPublished)
      .flatMap((m) =>
        m.lessons
          .filter((l) => l.title.toLowerCase().includes('challenge') || l.slug.includes('challenge'))
          .map((l) => ({
            moduleCode: m.moduleCode,
            title: l.title,
            slug: l.slug,
            summary: l.shortSummary,
            difficulty: l.difficultyLevel,
            minutes: l.estimatedMinutes,
          }))
      )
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
