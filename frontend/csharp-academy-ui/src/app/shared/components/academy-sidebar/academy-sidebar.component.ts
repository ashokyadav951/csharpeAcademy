import { Component, OnInit, computed, inject, output, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { filter } from 'rxjs';
import { AcademyApiService } from '../../../core/Services/academy-api.service';
import { SIDEBAR_MENU_SECTIONS } from '../../../core/Constant/sidebar-menu.config';
import { SidebarSection, SidebarTopicItem } from '../../../core/Models/sidebar-nav.model';

@Component({
  selector: 'app-academy-sidebar',
  standalone: true,
  imports: [RouterLink, FormsModule],
  templateUrl: './academy-sidebar.component.html',
  styles: [
    `
      .csa-sidebar-shell {
        min-height: 0;
      }
      .sidebar-scroll {
        scrollbar-width: thin;
      }
      .sidebar-section-btn {
        background: var(--csa-surface-subtle);
        color: var(--csa-text);
        transition: background-color 0.15s ease, color 0.15s ease;
      }
      .sidebar-section-btn:hover {
        background: var(--csa-brand-soft);
        color: var(--csa-brand);
      }
      .section-icon {
        color: var(--csa-brand);
        font-size: 0.9rem;
      }
      .chevron-icon {
        color: var(--csa-text-muted);
      }
      .sidebar-nested-btn {
        background: transparent;
        color: var(--csa-text);
      }
      .sidebar-nested-btn:hover,
      .sidebar-nested-btn.has-active-child {
        background: var(--csa-brand-soft);
        color: var(--csa-brand);
      }
      .sidebar-link {
        color: var(--csa-text-muted);
        transition: background-color 0.12s ease, color 0.12s ease;
      }
      .sidebar-link:hover {
        background: var(--csa-brand-soft);
        color: var(--csa-brand);
      }
      .sidebar-link.active-item {
        background: var(--csa-brand) !important;
        color: #fff !important;
        font-weight: 600;
      }
      .sidebar-link.active-item i {
        color: #fff !important;
      }
      .sidebar-link.active-item .sidebar-badge {
        background: rgba(255, 255, 255, 0.22);
        color: #fff;
      }
      .sidebar-upcoming {
        color: var(--csa-text-muted);
        opacity: 0.65;
        cursor: default;
      }
      .sidebar-badge {
        font-size: 0.64rem;
        padding: 0.18em 0.45em;
        font-variant-numeric: tabular-nums;
        line-height: 1.1;
      }
    `,
  ],
})
export class AcademySidebarComponent implements OnInit {
  private readonly router = inject(Router);
  private readonly api = inject(AcademyApiService);

  readonly collapseRequested = output<void>();

  readonly sections: SidebarSection[] = SIDEBAR_MENU_SECTIONS;
  readonly filterQuery = signal('');
  readonly currentUrl = signal('');
  readonly expandedSections = signal<string[]>(['csharp-tutorial']);
  readonly expandedTopics = signal<string[]>(['cs-syntax-group']);

  private readonly modulesById = computed(() => {
    const map = new Map<number, (ReturnType<typeof this.api.modules>)[number]>();
    for (const mod of this.api.modules()) {
      map.set(mod.id, mod);
    }
    return map;
  });

  private readonly lessonsBySlug = computed(() => {
    const map = new Map<string, (ReturnType<typeof this.api.modules>)[number]['lessons'][number]>();
    for (const mod of this.api.modules()) {
      for (const l of mod.lessons) {
        map.set(l.slug, l);
      }
    }
    return map;
  });

  private readonly completedSlugs = computed(() => {
    const set = new Set<string>();
    for (const mod of this.api.modules()) {
      for (const l of mod.lessons) {
        if (l.isCompleted) set.add(l.slug);
      }
    }
    return set;
  });

  readonly publishedModulesCount = computed(() =>
    this.api.modules().filter((m) => m.isPublished).length
  );

  readonly publishedCount = computed(() =>
    this.api.modules().reduce((sum, m) => sum + (m.isPublished ? m.lessonCount : 0), 0)
  );

  readonly totalExercisesCount = computed(() =>
    this.api.modules().reduce(
      (sum, m) => sum + (m.isPublished ? m.lessons.reduce((s, l) => s + l.exerciseCount, 0) : 0),
      0
    )
  );

  readonly totalExamplesCount = computed(() =>
    this.api.modules().reduce(
      (sum, m) => sum + (m.isPublished ? m.lessons.reduce((s, l) => s + l.exampleCount, 0) : 0),
      0
    )
  );

  readonly totalQuizQuestionsCount = computed(() =>
    this.api.modules().reduce(
      (sum, m) => sum + (m.isPublished ? m.lessons.reduce((s, l) => s + l.quizCount, 0) : 0),
      0
    )
  );

  readonly totalChallengesCount = computed(() =>
    this.api.modules().reduce(
      (sum, m) =>
        sum +
        (m.isPublished
          ? m.lessons.filter(
              (l) => l.title.toLowerCase().includes('challenge') || l.slug.includes('challenge')
            ).length
          : 0),
      0
    )
  );

  readonly completedCount = computed(() => this.completedSlugs().size);

  readonly filteredSections = computed<SidebarSection[]>(() => {
    const q = this.filterQuery().trim().toLowerCase();
    if (!q) return this.sections;

    const result: SidebarSection[] = [];
    for (const section of this.sections) {
      const sectionMatches = section.title.toLowerCase().includes(q);
      if (sectionMatches) {
        result.push(section);
        continue;
      }

      const matchedItems: SidebarTopicItem[] = [];
      for (const item of section.items) {
        const itemMatches = item.label.toLowerCase().includes(q);
        if (item.children && item.children.length > 0) {
          const matchedChildren = item.children.filter((c) => c.label.toLowerCase().includes(q));
          if (itemMatches || matchedChildren.length > 0) {
            matchedItems.push({
              ...item,
              children: itemMatches ? item.children : matchedChildren,
            });
          }
        } else if (itemMatches) {
          matchedItems.push(item);
        }
      }

      if (matchedItems.length > 0) {
        result.push({ ...section, items: matchedItems });
      }
    }
    return result;
  });

  ngOnInit(): void {
    this.syncActiveUrl(this.router.url);

    // Ensure dynamic sidebar counts are populated even on routes that don't fetch modules themselves.
    if (this.api.modules().length === 0) {
      this.api.getModules().subscribe({ error: () => {} });
    }

    this.router.events
      .pipe(filter((ev): ev is NavigationEnd => ev instanceof NavigationEnd))
      .subscribe((ev) => this.syncActiveUrl(ev.urlAfterRedirects));
  }

  getSectionBadge(section: SidebarSection): string | null {
    // Count distinct live published lesson slugs linked inside this section.
    const linkedLessonSlugs = new Set<string>();
    let liveRouteItems = 0;

    for (const item of section.items) {
      if (item.children && item.children.length > 0) {
        for (const child of item.children) {
          if (child.lessonSlug && this.lessonsBySlug().has(child.lessonSlug)) {
            linkedLessonSlugs.add(child.lessonSlug);
          }
        }
      } else if (item.lessonSlug && this.lessonsBySlug().has(item.lessonSlug)) {
        linkedLessonSlugs.add(item.lessonSlug);
      } else if (item.route) {
        liveRouteItems++;
      }
    }

    const total = linkedLessonSlugs.size + liveRouteItems;
    return total > 0 ? String(total) : null;
  }

  getItemBadge(item: SidebarTopicItem): string | null {
    // Nested accordion groups display the exact count of distinct live children inside the group
    // (fixes shared-moduleId groups like C# Math vs C# Strings showing the combined module total).
    if (item.children && item.children.length > 0) {
      const liveSlugs = new Set<string>();
      let liveOther = 0;
      for (const c of item.children) {
        if (c.lessonSlug && this.lessonsBySlug().has(c.lessonSlug)) {
          liveSlugs.add(c.lessonSlug);
        } else if (c.route && !c.lessonSlug) {
          liveOther++;
        }
      }
      const total = liveSlugs.size + liveOther;
      return total > 0 ? String(total) : null;
    }

    // Dedicated hub routes derive their live totals strictly from API signals.
    const route = this.normalizeRoute(item.route);
    switch (route) {
      case '/exercises':
        return this.totalExercisesCount() > 0 ? String(this.totalExercisesCount()) : null;
      case '/quizzes':
        return this.totalQuizQuestionsCount() > 0 ? String(this.totalQuizQuestionsCount()) : null;
      case '/examples':
        return this.totalExamplesCount() > 0 ? String(this.totalExamplesCount()) : null;
      case '/challenges':
        return this.totalChallengesCount() > 0 ? String(this.totalChallengesCount()) : null;
      case '/progress':
        return this.publishedCount() > 0 ? `${this.completedCount()}/${this.publishedCount()}` : null;
      case '/syllabus':
        return this.publishedModulesCount() > 0 ? String(this.publishedModulesCount()) : null;
      case '/exam-prep':
        return this.totalQuizQuestionsCount() > 0 ? String(this.totalQuizQuestionsCount()) : null;
      default:
        return null;
    }
  }

  toggleSection(id: string): void {
    this.expandedSections.update((curr) =>
      curr.includes(id) ? curr.filter((x) => x !== id) : [...curr, id]
    );
  }

  isSectionExpanded(id: string): boolean {
    if (this.filterQuery().trim().length > 0) return true;
    return this.expandedSections().includes(id);
  }

  toggleTopic(id: string): void {
    this.expandedTopics.update((curr) =>
      curr.includes(id) ? curr.filter((x) => x !== id) : [...curr, id]
    );
  }

  isTopicExpanded(id: string): boolean {
    if (this.filterQuery().trim().length > 0) return true;
    return this.expandedTopics().includes(id);
  }

  isItemActive(item: SidebarTopicItem): boolean {
    const target = this.normalizeRoute(item.route);
    if (!target) return false;
    const cleanCurrent = this.currentUrl().split('?')[0].split('#')[0];
    if (target === '/tutorials/introduction-to-csharp-syntax' && cleanCurrent === '/tutorials') {
      return item.id === 'syn-01';
    }
    return cleanCurrent === target;
  }

  hasActiveChild(item: SidebarTopicItem): boolean {
    return !!item.children?.some((child) => this.isItemActive(child));
  }

  isLessonCompleted(slug?: string): boolean {
    return !!slug && this.completedSlugs().has(slug);
  }

  private syncActiveUrl(url: string): void {
    this.currentUrl.set(url);
    const clean = url.split('?')[0].split('#')[0];

    // Auto-expand the parent section & nested topic accordion matching the active route
    const targetUrl = clean === '/tutorials' ? '/tutorials/introduction-to-csharp-syntax' : clean;
    for (const section of this.sections) {
      for (const item of section.items) {
        if (this.normalizeRoute(item.route) === targetUrl) {
          this.ensureExpanded(this.expandedSections, section.id);
        }
        if (item.children?.some((c) => this.normalizeRoute(c.route) === targetUrl)) {
          this.ensureExpanded(this.expandedSections, section.id);
          this.ensureExpanded(this.expandedTopics, item.id);
        }
      }
    }
  }

  private ensureExpanded(target: ReturnType<typeof signal<string[]>>, id: string): void {
    target.update((curr) => (curr.includes(id) ? curr : [...curr, id]));
  }

  private normalizeRoute(route?: string | string[]): string | null {
    if (!route) return null;
    if (typeof route === 'string') return route;
    return '/' + route.map((seg) => seg.replace(/^\/+/, '')).join('/');
  }
}
