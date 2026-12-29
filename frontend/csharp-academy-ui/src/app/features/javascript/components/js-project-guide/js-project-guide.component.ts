import { Component, EventEmitter, Input, Output } from '@angular/core';
import {
  PlaygroundLevelId,
  PlaygroundLevelStatus,
  PlaygroundProjectLevel,
} from '../../models/js-academy.models';

export type GuideTab = 'overview' | 'guide' | 'hints' | 'solution';

@Component({
  selector: 'app-js-project-guide',
  standalone: true,
  templateUrl: './js-project-guide.component.html',
  styleUrl: './js-project-guide.component.scss',
})
export class JsProjectGuideComponent {
  @Input({ required: true }) level!: PlaygroundProjectLevel;
  @Input() levelStatus: PlaygroundLevelStatus = 'available';
  @Input() guideTab: GuideTab = 'overview';
  @Input() hintsRevealed = 0;
  @Input() solutionRevealed = false;
  @Input() nextLevelId: PlaygroundLevelId | null = null;

  @Output() closeGuide = new EventEmitter<void>();
  @Output() tabChange = new EventEmitter<GuideTab>();
  @Output() revealHint = new EventEmitter<void>();
  @Output() revealSolution = new EventEmitter<void>();
  @Output() loadSolution = new EventEmitter<void>();
  @Output() completeLevel = new EventEmitter<void>();
  @Output() goNextLevel = new EventEmitter<void>();
}
