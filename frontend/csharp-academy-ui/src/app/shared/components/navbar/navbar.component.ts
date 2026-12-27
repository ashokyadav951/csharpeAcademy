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
  template: `
    <nav class="navbar navbar-expand-lg fixed-top border-bottom"
         style="height: var(--csa-navbar-height); background: var(--csa-surface); border-color: var(--csa-border) !important;">
      <div class="container-fluid px-3 px-lg-4">
        <a class="navbar-brand d-flex align-items-center gap-2 fw-bold" routerLink="/" style="color: var(--csa-text);">
          <span class="d-inline-flex align-items-center justify-content-center rounded-3 text-white"
                style="width:34px; height:34px; background: var(--csa-brand); font-size:0.95rem;">
            C#
          </span>
          <span class="d-none d-sm-inline">Learning Academy</span>
        </a>

        <button class="navbar-toggler border-0" type="button" data-bs-toggle="collapse" data-bs-target="#csaNavbar">
          <i class="bi bi-list fs-4"></i>
        </button>

        <div class="collapse navbar-collapse" id="csaNavbar">
          <ul class="navbar-nav me-auto mb-2 mb-lg-0 gap-lg-1">
            <li class="nav-item">
              <a class="nav-link fw-medium px-2 px-xl-3 rounded-2 text-nowrap" routerLink="/" routerLinkActive="active-pill"
                 [routerLinkActiveOptions]="{ exact: true }">Home</a>
            </li>
            <li class="nav-item">
              <a class="nav-link fw-medium px-2 px-xl-3 rounded-2 text-nowrap" routerLink="/tutorials" routerLinkActive="active-pill">Tutorials</a>
            </li>
            <li class="nav-item">
              <a class="nav-link fw-medium px-2 px-xl-3 rounded-2 text-nowrap" routerLink="/playground" routerLinkActive="active-pill">Playground</a>
            </li>
            <li class="nav-item">
              <a class="nav-link fw-medium px-2 px-xl-3 rounded-2 text-nowrap" routerLink="/exercises" routerLinkActive="active-pill">Exercises</a>
            </li>
            <li class="nav-item">
              <a class="nav-link fw-medium px-2 px-xl-3 rounded-2 text-nowrap" routerLink="/quizzes" routerLinkActive="active-pill">Quizzes</a>
            </li>
            <li class="nav-item">
              <a class="nav-link fw-medium px-2 px-xl-3 rounded-2 text-nowrap" routerLink="/progress" routerLinkActive="active-pill">Progress</a>
            </li>
          </ul>

          <div class="d-flex align-items-center gap-2 position-relative flex-shrink-0">
            <div class="input-group input-group-sm" style="width: 155px;">
              <span class="input-group-text bg-transparent border-end-0"><i class="bi bi-search text-muted"></i></span>
              <input type="text"
                     class="form-control border-start-0"
                     placeholder="Search lessons..."
                     [(ngModel)]="searchQuery"
                     (input)="onSearch()"
                     (focus)="showResults.set(true)"
                     (blur)="hideResultsDelayed()" />
            </div>

            @if (showResults() && searchResults().length > 0) {
              <div class="csa-card position-absolute end-0 top-100 mt-2 p-2 shadow-lg" style="width: 300px; z-index: 1060;">
                @for (item of searchResults(); track item.id) {
                  <button type="button"
                          class="dropdown-item rounded-2 py-2 px-2 text-start text-wrap"
                          (mousedown)="goToLesson(item.slug)">
                    <div class="fw-semibold small">{{ item.orderIndex }}. {{ item.title }}</div>
                    <div class="text-muted" style="font-size: 0.75rem;">{{ item.shortSummary }}</div>
                  </button>
                }
              </div>
            }

            <button type="button"
                    class="btn btn-sm btn-outline-secondary rounded-circle d-inline-flex align-items-center justify-content-center"
                    style="width:34px; height:34px;"
                    [attr.aria-label]="themeService.theme() === 'light' ? 'Switch to dark mode' : 'Switch to light mode'"
                    (click)="themeService.toggle()">
              <i class="bi" [class.bi-moon-stars]="themeService.theme() === 'light'" [class.bi-sun-fill]="themeService.theme() === 'dark'"></i>
            </button>

            <a routerLink="/progress"
               class="btn btn-sm d-none d-md-inline-flex align-items-center gap-1 rounded-pill px-3"
               style="background: var(--csa-brand-soft); color: var(--csa-brand); font-weight: 600;">
              <i class="bi bi-person-circle"></i>
              <span>Learner</span>
            </a>
          </div>
        </div>
      </div>
    </nav>
  `,
  styles: [
    `
      .nav-link {
        color: var(--csa-text-muted);
      }
      .nav-link:hover {
        color: var(--csa-brand);
      }
      .active-pill {
        color: var(--csa-brand) !important;
        background: var(--csa-brand-soft);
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
