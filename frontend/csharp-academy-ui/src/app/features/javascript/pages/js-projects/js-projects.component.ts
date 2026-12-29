import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { JsCurriculumService } from '../../services/js-curriculum.service';
import { ProjectSummary } from '../../models/js-academy.models';
import { JsPlaygroundRunnerComponent } from '../../components/js-playground-runner/js-playground-runner.component';

@Component({
  selector: 'app-js-projects',
  standalone: true,
  imports: [JsPlaygroundRunnerComponent],
  templateUrl: './js-projects.component.html',
  styleUrl: './js-projects.component.scss',
})
export class JsProjectsComponent implements OnInit {
  readonly curriculum = inject(JsCurriculumService);
  private readonly route = inject(ActivatedRoute);

  readonly selectedSlug = signal<string | null>(null);
  readonly statusFilter = signal<'all' | 'ready' | 'planned'>('all');
  readonly levelFilter = signal<string>('all');

  readonly readyCount = computed(() =>
    this.curriculum.projects().filter((p) => p.status === 'ready').length
  );

  readonly filteredProjects = computed(() => {
    const sf = this.statusFilter();
    const lf = this.levelFilter();
    return this.curriculum.projects().filter((p) => {
      if (sf !== 'all' && p.status !== sf) return false;
      if (lf !== 'all' && p.level !== lf) return false;
      return true;
    });
  });

  readonly activeProject = computed<ProjectSummary | null>(() => {
    const slug = this.selectedSlug();
    const list = this.curriculum.projects();
    if (!slug) return null;
    return list.find((p) => p.slug === slug) ?? null;
  });

  ngOnInit(): void {
    this.curriculum.ensureCatalog().catch(() => {});
    const p = this.route.snapshot.queryParamMap.get('project');
    if (p) this.selectedSlug.set(p);
  }

  openProject(proj: ProjectSummary): void {
    this.selectedSlug.set(proj.slug);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  closeProject(): void {
    this.selectedSlug.set(null);
  }

  diffClass(level: string): string {
    if (level === 'Beginner') return 'jsa-diff-beginner';
    if (level === 'Advanced') return 'jsa-diff-advanced';
    return 'jsa-diff-intermediate';
  }
}
