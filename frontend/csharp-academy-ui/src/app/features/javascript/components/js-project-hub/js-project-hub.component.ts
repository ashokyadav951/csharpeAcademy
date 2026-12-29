import { Component, EventEmitter, Input, Output } from '@angular/core';
import {
  PlaygroundLevelId,
  PlaygroundLevelStatus,
  PlaygroundProject,
} from '../../models/js-academy.models';

export interface ProjectCardStats {
  completed: number;
  total: number;
  pct: number;
  nextLevelId: PlaygroundLevelId;
}

@Component({
  selector: 'app-js-project-hub',
  standalone: true,
  templateUrl: './js-project-hub.component.html',
  styleUrl: './js-project-hub.component.scss',
})
export class JsProjectHubComponent {
  @Input({ required: true }) projects: PlaygroundProject[] = [];
  @Input({ required: true }) levelMeta: { id: PlaygroundLevelId; label: string; short: string }[] = [];
  @Input() totalCompletedLevels = 0;
  @Input() overallProjectPct = 0;
  @Input({ required: true }) statsFn!: (projectId: string) => ProjectCardStats;
  @Input({ required: true }) statusFn!: (
    projectId: string,
    levelId: PlaygroundLevelId
  ) => PlaygroundLevelStatus;

  @Output() openProject = new EventEmitter<{ projectId: string; levelId?: PlaygroundLevelId }>();
  @Output() openSandbox = new EventEmitter<void>();
}
