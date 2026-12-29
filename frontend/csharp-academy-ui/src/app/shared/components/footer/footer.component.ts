import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AcademyApiService } from '../../../core/Services/academy-api.service';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './footer.component.html',
  styles: [
    `
      .csa-footer {
        background: var(--csa-surface);
        border-color: var(--csa-border) !important;
      }
      .csa-footer-link {
        color: var(--csa-text-muted);
        text-decoration: none;
        transition: color 0.15s ease;
      }
      .csa-footer-link:hover {
        color: var(--csa-brand);
      }
    `,
  ],
})
export class FooterComponent {
  private readonly api = inject(AcademyApiService);

  readonly currentYear = new Date().getFullYear();

  readonly publishedModulesCount = computed(
    () => this.api.modules().filter((m) => m.isPublished).length
  );

  readonly publishedLessonsCount = computed(() =>
    this.api.modules().reduce((sum, m) => sum + (m.isPublished ? m.lessonCount : 0), 0)
  );
}
