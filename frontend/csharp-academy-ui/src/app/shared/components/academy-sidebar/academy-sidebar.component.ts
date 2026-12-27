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
  template: `
    <div class="csa-card p-3 h-100 d-flex flex-column csa-sidebar-shell">
      <!-- Header -->
      <div class="d-flex align-items-center justify-content-between mb-2">
        <div class="d-flex align-items-center gap-2">
          <i class="bi bi-list-nested text-primary"></i>
          <strong class="small text-uppercase text-muted">C# Curriculum</strong>
        </div>
        <button type="button"
                class="btn btn-sm btn-link p-0 text-muted"
                title="Collapse sidebar"
                aria-label="Collapse sidebar"
                (click)="collapseRequested.emit()">
          <i class="bi bi-layout-sidebar-inset"></i>
        </button>
      </div>

      <!-- Search Filter -->
      <div class="input-group input-group-sm mb-3">
        <span class="input-group-text bg-transparent"><i class="bi bi-search text-muted"></i></span>
        <input type="text"
               class="form-control"
               placeholder="Search topics..."
               aria-label="Search sidebar topics"
               [ngModel]="filterQuery()"
               (ngModelChange)="filterQuery.set($event)" />
        @if (filterQuery()) {
          <button type="button" class="btn btn-outline-secondary" (click)="filterQuery.set('')" aria-label="Clear search">
            <i class="bi bi-x"></i>
          </button>
        }
      </div>

      <!-- Scrollable Hierarchical Sections -->
      <nav class="flex-grow-1 overflow-auto pe-1 sidebar-scroll" aria-label="C# Tutorial Sidebar Navigation">
        @for (section of filteredSections(); track section.id) {
          <div class="sidebar-section mb-2">
            <!-- Section Header -->
            <button type="button"
                    class="sidebar-section-btn w-100 d-flex align-items-center justify-content-between px-2 py-2 rounded-2 border-0"
                    [attr.aria-expanded]="isSectionExpanded(section.id)"
                    (click)="toggleSection(section.id)">
              <span class="d-flex align-items-center gap-2 text-truncate fw-bold small">
                <i class="bi {{ section.icon }} section-icon"></i>
                <span class="text-truncate">{{ section.title }}</span>
              </span>
              <i class="bi small chevron-icon"
                 [class.bi-chevron-down]="isSectionExpanded(section.id)"
                 [class.bi-chevron-right]="!isSectionExpanded(section.id)"></i>
            </button>

            <!-- Section Items -->
            @if (isSectionExpanded(section.id)) {
              <div class="sidebar-items mt-1 ps-1">
                @for (item of section.items; track item.id) {
                  <!-- Nested Accordion Topic -->
                  @if (item.children && item.children.length > 0) {
                    <div class="sidebar-nested-group mb-1">
                      <button type="button"
                              class="sidebar-nested-btn w-100 d-flex align-items-center justify-content-between px-2 py-1 rounded-2 border-0 small"
                              [class.has-active-child]="hasActiveChild(item)"
                              [attr.aria-expanded]="isTopicExpanded(item.id)"
                              (click)="toggleTopic(item.id)">
                        <span class="d-flex align-items-center gap-2 text-truncate fw-semibold">
                          <i class="bi small"
                             [class.bi-folder2-open]="isTopicExpanded(item.id)"
                             [class.bi-folder2]="!isTopicExpanded(item.id)"></i>
                          <span class="text-truncate">{{ item.label }}</span>
                        </span>
                        <span class="d-flex align-items-center gap-1 flex-shrink-0">
                          @if (item.badge) {
                            <span class="badge csa-badge-brand sidebar-badge">{{ item.badge }}</span>
                          }
                          <i class="bi small chevron-icon"
                             [class.bi-caret-down-fill]="isTopicExpanded(item.id)"
                             [class.bi-caret-right-fill]="!isTopicExpanded(item.id)"></i>
                        </span>
                      </button>

                      @if (isTopicExpanded(item.id)) {
                        <div class="sidebar-children ms-3 ps-2 border-start mt-1" style="border-color: var(--csa-border) !important;">
                          @for (child of item.children; track child.id) {
                            @if (child.route) {
                              <a [routerLink]="child.route"
                                 class="sidebar-link d-flex align-items-center justify-content-between gap-2 px-2 py-1 rounded-2 text-decoration-none small mb-1"
                                 [class.active-item]="isItemActive(child)">
                                <span class="d-flex align-items-center gap-2 text-truncate">
                                  @if (isLessonCompleted(child.lessonSlug)) {
                                    <i class="bi bi-check-circle-fill text-success flex-shrink-0"></i>
                                  } @else {
                                    <i class="bi bi-dot flex-shrink-0 fs-6 lh-1"></i>
                                  }
                                  <span class="text-truncate">{{ child.label }}</span>
                                </span>
                              </a>
                            } @else {
                              <div class="sidebar-upcoming d-flex align-items-center justify-content-between gap-2 px-2 py-1 small mb-1">
                                <span class="text-truncate">{{ child.label }}</span>
                                <span class="badge bg-secondary-subtle text-secondary sidebar-badge">Soon</span>
                              </div>
                            }
                          }
                        </div>
                      }
                    </div>
                  } @else if (item.route) {
                    <!-- Real Navigable Topic Link -->
                    <a [routerLink]="item.route"
                       class="sidebar-link d-flex align-items-center justify-content-between gap-2 px-2 py-1 rounded-2 text-decoration-none small mb-1"
                       [class.active-item]="isItemActive(item)">
                      <span class="d-flex align-items-center gap-2 text-truncate">
                        @if (isLessonCompleted(item.lessonSlug)) {
                          <i class="bi bi-check-circle-fill text-success flex-shrink-0"></i>
                        } @else if (item.icon) {
                          <i class="bi {{ item.icon }} flex-shrink-0"></i>
                        } @else {
                          <i class="bi bi-circle flex-shrink-0" style="font-size: 0.55rem;"></i>
                        }
                        <span class="text-truncate">{{ item.label }}</span>
                      </span>
                      @if (item.badge) {
                        <span class="badge csa-badge-brand sidebar-badge">{{ item.badge }}</span>
                      }
                    </a>
                  } @else {
                    <!-- Non-clickable Upcoming Topic (no dead links) -->
                    <div class="sidebar-upcoming d-flex align-items-center justify-content-between gap-2 px-2 py-1 small mb-1"
                         title="Content coming soon">
                      <span class="d-flex align-items-center gap-2 text-truncate">
                        <i class="bi bi-lock flex-shrink-0" style="font-size: 0.7rem;"></i>
                        <span class="text-truncate">{{ item.label }}</span>
                      </span>
                      <span class="badge bg-secondary-subtle text-secondary sidebar-badge">Soon</span>
                    </div>
                  }
                }
              </div>
            }
          </div>
        } @empty {
          <div class="text-center text-muted small py-4">
            <i class="bi bi-search d-block fs-4 mb-1"></i>
            No matching topics found.
          </div>
        }
      </nav>

      <!-- Subtle Footer Summary -->
      <div class="pt-2 mt-2 border-top small text-muted d-flex justify-content-between"
           style="border-color: var(--csa-border) !important; font-size: 0.74rem;">
        <span><i class="bi bi-check-circle-fill text-success me-1"></i>Modules 01–05 Live</span>
        <span>{{ completedCount() }}/{{ publishedCount() }} done</span>
      </div>
    </div>
  `,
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
      .sidebar-upcoming {
        color: var(--csa-text-muted);
        opacity: 0.65;
        cursor: default;
      }
      .sidebar-badge {
        font-size: 0.64rem;
        padding: 0.18em 0.45em;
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

  private readonly completedSlugs = computed(() => {
    const set = new Set<string>();
    for (const mod of this.api.modules()) {
      for (const l of mod.lessons) {
        if (l.isCompleted) set.add(l.slug);
      }
    }
    return set;
  });

  readonly publishedCount = computed(() =>
    this.api.modules().reduce((sum, m) => sum + (m.isPublished ? m.lessonCount : 0), 0) || 53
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

    this.router.events
      .pipe(filter((ev): ev is NavigationEnd => ev instanceof NavigationEnd))
      .subscribe((ev) => this.syncActiveUrl(ev.urlAfterRedirects));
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
