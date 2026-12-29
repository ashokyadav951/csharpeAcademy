import { Component, input } from '@angular/core';
import { CodeExecutionResponse } from '../../../core/Models/academy.models';

@Component({
  selector: 'app-output-console',
  standalone: true,
  templateUrl: './output-console.component.html',
})
export class OutputConsoleComponent {
  readonly result = input<CodeExecutionResponse | null>(null);
  readonly loading = input<boolean>(false);
}
