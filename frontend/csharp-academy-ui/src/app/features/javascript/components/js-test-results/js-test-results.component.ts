import { Component, input } from '@angular/core';
import { MultiTestGradeResult } from '../../models/js-academy.models';

@Component({
  selector: 'app-js-test-results',
  standalone: true,
  template: `
    @if (grade(); as g) {
      <div class="mtr-panel mt-3 p-3 rounded-3">
        <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-2">
          <div class="d-flex flex-wrap align-items-center gap-2">
            <span
              class="badge rounded-pill px-2 py-1"
              [class.bg-success-subtle]="g.allPassed"
              [class.text-success]="g.allPassed"
              [class.bg-danger-subtle]="!g.allPassed"
              [class.text-danger]="!g.allPassed"
            >
              <i class="bi me-1" [class.bi-check-circle-fill]="g.allPassed" [class.bi-x-circle-fill]="!g.allPassed"></i>
              {{ g.allPassed ? 'ALL TESTS PASSED' : g.timedOut ? 'TIMEOUT' : 'TESTS FAILED' }}
            </span>
            <span class="small fw-semibold tabular-nums">
              {{ g.passedCount }}/{{ g.total }} passed ({{ g.percentage }}%)
            </span>
            <span class="tiny text-jsa-muted tabular-nums">• {{ g.failedCount }} failed • {{ g.durationMs }}ms</span>
          </div>
          <span class="tiny text-jsa-muted"><i class="bi bi-shield-check me-1"></i>Web Worker Isolated</span>
        </div>

        <div class="jsa-progress mb-3" style="height: 5px;">
          <div
            class="jsa-progress-fill"
            [style.width.%]="g.percentage"
            [style.background]="g.allPassed ? 'var(--jsa-teal)' : '#ef4444'"
          ></div>
        </div>

        @if (g.errorMessage) {
          <div class="alert alert-danger py-2 px-3 small mb-2 font-mono">{{ g.errorMessage }}</div>
        }

        <div class="d-flex flex-column gap-2">
          @for (tc of g.cases; track tc.index) {
            <div class="mtr-case p-2 px-3 rounded-2" [class.pass]="tc.passed" [class.fail]="!tc.passed">
              <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-1">
                <span class="small fw-bold">{{ tc.name }}</span>
                <span class="badge rounded-pill" [class.bg-success]="tc.passed" [class.bg-danger]="!tc.passed">
                  {{ tc.passed ? 'PASS' : 'FAIL' }}
                </span>
              </div>
              <div class="tiny font-mono text-jsa-muted">Input: {{ tc.inputDisplay }}</div>
              <div class="tiny font-mono">
                <span class="text-jsa-muted">Expected:</span> {{ tc.expectedDisplay }}
                <span class="mx-2 opacity-50">|</span>
                <span class="text-jsa-muted">Actual:</span>
                <span [class.text-success]="tc.passed" [class.text-danger]="!tc.passed">{{ tc.actualDisplay }}</span>
              </div>
              @if (tc.error) {
                <div class="tiny font-mono text-danger mt-1">{{ tc.error }}</div>
              }
            </div>
          }
        </div>
      </div>
    }
  `,
  styles: [
    `
      .mtr-panel {
        background: var(--jsa-surface-subtle);
        border: 1px solid var(--jsa-border);
      }
      .mtr-case {
        background: var(--jsa-surface);
        border: 1px solid var(--jsa-border);
        border-left: 3px solid transparent;
      }
      .mtr-case.pass {
        border-left-color: var(--jsa-teal);
      }
      .mtr-case.fail {
        border-left-color: #ef4444;
      }
    `,
  ],
})
export class JsTestResultsComponent {
  readonly grade = input<MultiTestGradeResult | null>(null);
}
