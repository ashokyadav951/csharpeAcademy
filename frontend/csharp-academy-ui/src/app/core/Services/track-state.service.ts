import { Injectable, inject, signal } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { filter } from 'rxjs';
import { JsCurriculumService } from '../../features/javascript/services/js-curriculum.service';

export type LearningTrack = 'csharp' | 'javascript';

const TRACK_STORAGE_KEY = 'dev_academy_active_track';

@Injectable({ providedIn: 'root' })
export class TrackStateService {
  private readonly router = inject(Router);
  private readonly jsCurriculum = inject(JsCurriculumService);

  readonly activeTrack = signal<LearningTrack>(this.loadInitialTrack());

  constructor() {
    this.syncFromUrl(this.router.url);
    this.router.events
      .pipe(filter((e): e is NavigationEnd => e instanceof NavigationEnd))
      .subscribe((e) => this.syncFromUrl(e.urlAfterRedirects));
  }

  switchTrack(track: LearningTrack): void {
    this.activeTrack.set(track);
    this.persist(track);
    if (track === 'javascript') {
      this.jsCurriculum.ensureCatalog().catch(() => {});
      this.router.navigate(['/learn/javascript']);
    } else {
      this.router.navigate(['/learn/csharp']);
    }
  }

  private syncFromUrl(url: string): void {
    const cleanPath = url.split('?')[0].split('#')[0];
    if (cleanPath.startsWith('/learn/javascript')) {
      this.activeTrack.set('javascript');
      this.persist('javascript');
      this.jsCurriculum.ensureCatalog().catch(() => {});
    } else {
      // Root '/' and all C# routes (/learn/csharp/..., /tutorials/..., etc.) activate C# track
      this.activeTrack.set('csharp');
      this.persist('csharp');
    }
  }

  private loadInitialTrack(): LearningTrack {
    try {
      const saved = localStorage.getItem(TRACK_STORAGE_KEY);
      if (saved === 'javascript' || saved === 'csharp') return saved;
    } catch {
      // Ignore storage errors
    }
    return 'csharp';
  }

  private persist(track: LearningTrack): void {
    try {
      localStorage.setItem(TRACK_STORAGE_KEY, track);
    } catch {
      // Ignore storage errors
    }
  }
}
