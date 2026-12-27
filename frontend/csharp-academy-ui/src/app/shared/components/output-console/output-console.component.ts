import { Component, input } from '@angular/core';
import { CodeExecutionResponse } from '../../../core/Models/academy.models';

@Component({
  selector: 'app-output-console',
  standalone: true,
  template: `
    <div class="csa-card overflow-hidden">
      <div class="d-flex align-items-center justify-content-between px-3 py-2 border-bottom"
           style="background: var(--csa-surface-subtle); border-color: var(--csa-border) !important;">
        <div class="d-flex align-items-center gap-2">
          <i class="bi bi-terminal text-primary"></i>
          <strong class="small">Execution Output</strong>
          @if (result(); as r) {
            <span class="badge rounded-pill"
                  [class.bg-success]="r.isSuccess"
                  [class.bg-danger]="!r.isSuccess && r.status !== 'RunnerUnavailable'"
                  [class.bg-warning]="r.status === 'RunnerUnavailable'"
                  [class.text-dark]="r.status === 'RunnerUnavailable'">
              {{ r.status }}
            </span>
          }
        </div>
        @if (result(); as r) {
          <div class="small text-muted d-flex align-items-center gap-3 font-mono">
            <span>Exit: {{ r.exitCode }}</span>
            <span><i class="bi bi-stopwatch me-1"></i>{{ r.executionTimeMs }} ms</span>
          </div>
        }
      </div>

      <div class="p-3" style="background: #0d1117; min-height: 150px;">
        @if (loading()) {
          <div class="d-flex align-items-center gap-2 text-info font-mono small">
            <span class="spinner-border spinner-border-sm"></span>
            <span>Compiling &amp; executing inside isolated C# sandbox...</span>
          </div>
        } @else if (result(); as r) {
          @if (r.friendlyHintHinglish) {
            <div class="alert py-2 px-3 small mb-2"
                 [class.alert-warning]="r.status === 'RunnerUnavailable'"
                 [class.alert-danger]="r.status !== 'RunnerUnavailable'">
              <i class="bi bi-lightbulb-fill me-1"></i> {{ r.friendlyHintHinglish }}
            </div>
          }

          @if (r.standardOutput) {
            <div class="text-uppercase small mb-1" style="color:#8b949e; font-size:0.7rem;">stdout</div>
            <pre class="mb-2 font-mono" style="color:#7ee787; white-space:pre-wrap; font-size:0.86rem;">{{ r.standardOutput }}</pre>
          }

          @if (r.compilerErrors && r.compilerErrors.length > 0) {
            <div class="text-uppercase small mb-1 mt-2" style="color:#f85149; font-size:0.7rem;">Compiler Errors</div>
            <ul class="list-unstyled mb-2 font-mono small" style="color:#ffa198;">
              @for (err of r.compilerErrors; track err) {
                <li class="mb-1"><i class="bi bi-x-circle me-1"></i>{{ err }}</li>
              }
            </ul>
          }

          @if (r.standardError) {
            <div class="text-uppercase small mb-1 mt-2" style="color:#f85149; font-size:0.7rem;">stderr</div>
            <pre class="mb-0 font-mono" style="color:#ffa198; white-space:pre-wrap; font-size:0.82rem;">{{ r.standardError }}</pre>
          }

          @if (!r.standardOutput && !r.standardError && r.isSuccess) {
            <span class="font-mono small" style="color:#8b949e;">(Program completed with no console output.)</span>
          }
        } @else {
          <div class="font-mono small" style="color:#8b949e;">
            Click <strong>Run Code</strong> (or press <strong>Ctrl + Enter</strong>) to compile and execute C# code.
          </div>
        }
      </div>
    </div>
  `,
})
export class OutputConsoleComponent {
  readonly result = input<CodeExecutionResponse | null>(null);
  readonly loading = input<boolean>(false);
}
