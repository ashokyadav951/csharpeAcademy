import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ThemeService } from '../../../core/Services/theme.service';
import { AcademyApiService } from '../../../core/Services/academy-api.service';
import { LessonSummary } from '../../../core/Models/academy.models';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, FormsModule],
  templateUrl: './navbar.component.html',
  styles: [
    `
      .csa-navbar .nav-link {
        color: var(--csa-text-muted);
        font-size: 0.92rem;
      }
      .csa-navbar .nav-link:hover {
        color: var(--csa-brand);
      }
      .active-pill {
        color: var(--csa-brand) !important;
        background: var(--csa-brand-soft);
      }
      .csa-search-box {
        width: 190px;
      }
      @media (min-width: 992px) and (max-width: 1199.98px) {
        .csa-navbar .nav-link {
          font-size: 0.85rem;
          padding-left: 0.55rem !important;
          padding-right: 0.55rem !important;
        }
        .csa-search-box {
          width: 165px;
        }
      }
      @media (max-width: 991.98px) {
        .csa-navbar-collapse {
          background: var(--csa-surface);
          padding: 0.75rem 0.25rem 0.85rem;
          border-top: 1px solid var(--csa-border);
          margin-top: 0.5rem;
        }
        .csa-nav-actions {
          flex-wrap: wrap;
        }
        .csa-search-box {
          flex: 1 1 175px;
          width: auto;
        }
      }
    `,
  ],
})
export class NavbarComponent {
  readonly themeService = inject(ThemeService);
  private readonly api = inject(AcademyApiService);
  private readonly router = inject(Router);

  searchQuery = '';
  readonly searchResults = signal<LessonSummary[]>([]);
  readonly showResults = signal(false);

  onSearch(): void {
    const q = this.searchQuery.trim();
    if (q.length < 2) {
      this.searchResults.set([]);
      return;
    }
    this.api.searchLessons(q).subscribe({
      next: (res) => {
        this.searchResults.set(res.slice(0, 6));
        this.showResults.set(true);
      },
      error: () => this.searchResults.set([]),
    });
  }

  goToLesson(slug: string): void {
    this.showResults.set(false);
    this.searchQuery = '';
    this.router.navigate(['/tutorials', slug]);
  }

  hideResultsDelayed(): void {
    setTimeout(() => this.showResults.set(false), 180);
  }
}
