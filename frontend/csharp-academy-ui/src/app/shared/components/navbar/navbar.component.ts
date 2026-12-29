import { Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ThemeService } from '../../../core/Services/theme.service';
import { AcademyApiService } from '../../../core/Services/academy-api.service';
import { LearningTrack, TrackStateService } from '../../../core/Services/track-state.service';
import { JsCurriculumService } from '../../../features/javascript/services/js-curriculum.service';

interface NavSearchItem {
  key: string;
  title: string;
  subtitle: string;
  route: string[];
}

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, FormsModule],
  templateUrl: './navbar.component.html',
  styles: [
    `
      .csa-navbar .nav-link {
        color: var(--csa-text-muted);
        font-size: 0.9rem;
      }
      .csa-navbar .nav-link:hover {
        color: var(--csa-brand);
      }
      .active-pill {
        color: var(--csa-brand) !important;
        background: var(--csa-brand-soft);
      }
      .track-switcher {
        display: inline-flex;
        align-items: center;
        padding: 2px;
        border-radius: 999px;
        background: var(--jsa-surface-alt, #f1f5f9);
        border: 1px solid var(--csa-border);
        flex-shrink: 0;
      }
      .track-btn {
        border: 0;
        background: transparent;
        color: var(--csa-text-muted);
        font-size: 0.76rem;
        font-weight: 700;
        padding: 0.24rem 0.62rem;
        border-radius: 999px;
        cursor: pointer;
        white-space: nowrap;
        transition: background 0.14s ease, color 0.14s ease;
      }
      .track-btn.active-cs {
        background: var(--csa-brand);
        color: #fff;
      }
      .track-btn.active-js {
        background: var(--jsa-js-gold, #f7df1e);
        color: #111827;
      }
      .csa-search-box {
        width: 158px;
      }
      @media (min-width: 992px) and (max-width: 1399.98px) {
        .csa-navbar .nav-link {
          font-size: 0.84rem;
          padding-left: 0.45rem !important;
          padding-right: 0.45rem !important;
        }
        .csa-search-box {
          width: 138px;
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
  readonly trackState = inject(TrackStateService);
  private readonly api = inject(AcademyApiService);
  private readonly jsCurriculum = inject(JsCurriculumService);
  private readonly router = inject(Router);

  searchQuery = '';
  readonly searchResults = signal<NavSearchItem[]>([]);
  readonly showResults = signal(false);

  readonly isJsTrack = computed(() => this.trackState.activeTrack() === 'javascript');

  readonly navLinks = computed(() =>
    this.isJsTrack()
      ? [
          { label: 'Home', path: '/learn/javascript', exact: true },
          { label: 'Tutorials', path: '/learn/javascript/tutorials', exact: false },
          { label: 'Playground', path: '/learn/javascript/playground', exact: false },
          { label: 'Exercises', path: '/learn/javascript/exercises', exact: false },
          { label: 'Quizzes', path: '/learn/javascript/quizzes', exact: false },
          { label: 'Projects', path: '/learn/javascript/projects', exact: false },
          { label: 'Progress', path: '/learn/javascript/progress', exact: false },
        ]
      : [
          { label: 'Home', path: '/', exact: true },
          { label: 'Tutorials', path: '/tutorials', exact: false },
          { label: 'Playground', path: '/playground', exact: false },
          { label: 'Exercises', path: '/exercises', exact: false },
          { label: 'Quizzes', path: '/quizzes', exact: false },
          { label: 'Progress', path: '/progress', exact: false },
        ]
  );

  readonly progressRoute = computed(() =>
    this.isJsTrack() ? '/learn/javascript/progress' : '/progress'
  );

  switchTrack(track: LearningTrack): void {
    this.searchQuery = '';
    this.searchResults.set([]);
    this.showResults.set(false);
    this.trackState.switchTrack(track);
  }

  onSearch(): void {
    const q = this.searchQuery.trim();
    if (q.length < 2) {
      this.searchResults.set([]);
      return;
    }

    if (this.isJsTrack()) {
      const ql = q.toLowerCase();
      const lessons = this.jsCurriculum
        .publishedLessons()
        .filter(
          (l) =>
            l.title.toLowerCase().includes(ql) ||
            l.moduleTitle.toLowerCase().includes(ql) ||
            l.runtimeBadge.toLowerCase().includes(ql)
        )
        .slice(0, 6)
        .map((l) => ({
          key: `js-${l.slug}`,
          title: `${l.moduleCode} • ${l.title}`,
          subtitle: `${l.runtimeBadge} • ${l.difficulty}`,
          route: ['/learn/javascript/tutorials', l.slug],
        }));
      this.searchResults.set(lessons);
      this.showResults.set(true);
      return;
    }

    this.api.searchLessons(q).subscribe({
      next: (res) => {
        this.searchResults.set(
          res.slice(0, 6).map((item) => ({
            key: `cs-${item.id}`,
            title: `${item.orderIndex}. ${item.title}`,
            subtitle: item.shortSummary,
            route: ['/tutorials', item.slug],
          }))
        );
        this.showResults.set(true);
      },
      error: () => this.searchResults.set([]),
    });
  }

  goToResult(route: string[]): void {
    this.showResults.set(false);
    this.searchQuery = '';
    this.router.navigate(route);
  }

  hideResultsDelayed(): void {
    setTimeout(() => this.showResults.set(false), 180);
  }
}
