import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { CourseModule } from '../../core/Models/academy.models';

@Component({
  selector: 'app-study-plan',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './study-plan.component.html',
})
export class StudyPlanComponent implements OnInit {
  private readonly api = inject(AcademyApiService);
  readonly loading = signal(true);
  readonly modules = signal<CourseModule[]>([]);

  readonly tracks = computed(() => {
    const pub = this.modules().filter((m) => m.isPublished);
    const groups = [
      { label: 'Track 1', title: 'Core Fundamentals & Syntax', mods: pub.slice(0, 6) },
      { label: 'Track 2', title: 'Control Flow & Loops', mods: pub.slice(6, 12) },
      { label: 'Track 3', title: 'Arrays, Methods & OOP', mods: pub.slice(12, 16) },
      { label: 'Track 4', title: 'Modern .NET, Data Structures & Web APIs', mods: pub.slice(16) },
    ];
    return groups
      .filter((g) => g.mods.length > 0)
      .map((g) => ({
        label: g.label,
        title: g.title,
        modules: g.mods,
        hours: g.mods.reduce((sum, m) => sum + m.estimatedHours, 0),
      }));
  });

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
