import { Component, input } from '@angular/core';
import { DiagramId } from '../../models/js-academy.models';

@Component({
  selector: 'app-js-visual-diagram',
  standalone: true,
  templateUrl: './js-visual-diagram.component.html',
  styleUrl: './js-visual-diagram.component.scss',
})
export class JsVisualDiagramComponent {
  readonly diagramId = input.required<DiagramId>();
}
