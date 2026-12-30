import { Injectable } from '@angular/core';
import {
  MultiTestCase,
  MultiTestGradeResult,
  MultiTestResultItem,
} from '../models/js-academy.models';
import { buildMultiTestWorkerSource, formatValue } from './grader-utils';

export interface MultiTestGradeRequest {
  code: string;
  functionName: string;
  testCases: MultiTestCase[];
  timeoutMs?: number;
}

@Injectable({ providedIn: 'root' })
export class JsMultiTestGraderService {
  /**
   * Executes student code inside an isolated Blob Web Worker (zero DOM / localStorage access).
   * Terminates the worker immediately on timeout to hard-kill runaway infinite loops.
   */
  grade(request: MultiTestGradeRequest): Promise<MultiTestGradeResult> {
    const timeoutMs = request.timeoutMs ?? 2500;
    const total = request.testCases.length;

    if (typeof Worker === 'undefined' || typeof Blob === 'undefined' || typeof URL === 'undefined') {
      return Promise.resolve({
        total,
        passedCount: 0,
        failedCount: total,
        percentage: 0,
        allPassed: false,
        timedOut: false,
        errorMessage: 'Web Worker is not supported in this environment.',
        durationMs: 0,
        cases: [],
      });
    }

    const blob = new Blob([buildMultiTestWorkerSource()], { type: 'text/javascript' });
    const workerUrl = URL.createObjectURL(blob);
    const worker = new Worker(workerUrl);

    return new Promise<MultiTestGradeResult>((resolve) => {
      let settled = false;

      const cleanup = () => {
        clearTimeout(timer);
        worker.terminate();
        URL.revokeObjectURL(workerUrl);
      };

      const finish = (res: MultiTestGradeResult) => {
        if (settled) return;
        settled = true;
        cleanup();
        resolve(res);
      };

      const timer = setTimeout(() => {
        const failedCases: MultiTestResultItem[] = request.testCases.map((tc, i) => ({
          index: i + 1,
          name: tc.name || `Test ${i + 1}`,
          passed: false,
          inputDisplay: `(${tc.input.map((v) => formatValue(v)).join(', ')})`,
          expectedDisplay: formatValue(tc.expected),
          actualDisplay: 'Timed out',
          error: `Worker terminated after ${timeoutMs}ms (possible infinite loop).`,
        }));
        finish({
          total,
          passedCount: 0,
          failedCount: total,
          percentage: 0,
          allPassed: false,
          timedOut: true,
          errorMessage: `Execution stopped after ${timeoutMs}ms — infinite loop check karein.`,
          durationMs: timeoutMs,
          cases: failedCases,
        });
      }, timeoutMs);

      worker.onmessage = (evt: MessageEvent) => {
        const data = evt.data;
        if (!data) return;

        if (data.type === 'compile-error') {
          const failedCases: MultiTestResultItem[] = request.testCases.map((tc, i) => ({
            index: i + 1,
            name: tc.name || `Test ${i + 1}`,
            passed: false,
            inputDisplay: `(${tc.input.map((v) => formatValue(v)).join(', ')})`,
            expectedDisplay: formatValue(tc.expected),
            actualDisplay: 'Not executed',
            error: String(data.errorMessage ?? 'Compilation/runtime error'),
          }));
          finish({
            total,
            passedCount: 0,
            failedCount: total,
            percentage: 0,
            allPassed: false,
            timedOut: false,
            errorMessage: String(data.errorMessage ?? 'Compilation/runtime error'),
            durationMs: Number(data.durationMs ?? 0),
            cases: failedCases,
          });
          return;
        }

        if (data.type === 'result') {
          const cases = (data.cases ?? []) as MultiTestResultItem[];
          const passedCount = cases.filter((c) => c.passed).length;
          const failedCount = Math.max(0, total - passedCount);
          const percentage = total > 0 ? Math.round((passedCount / total) * 100) : 0;
          finish({
            total,
            passedCount,
            failedCount,
            percentage,
            allPassed: total > 0 && passedCount === total,
            timedOut: false,
            durationMs: Number(data.durationMs ?? 0),
            cases,
          });
        }
      };

      worker.onerror = (evt) => {
        finish({
          total,
          passedCount: 0,
          failedCount: total,
          percentage: 0,
          allPassed: false,
          timedOut: false,
          errorMessage: evt.message || 'Worker runtime error.',
          durationMs: 0,
          cases: [],
        });
      };

      try {
        worker.postMessage({
          code: request.code,
          functionName: request.functionName,
          testCases: request.testCases,
        });
      } catch (err) {
        finish({
          total,
          passedCount: 0,
          failedCount: total,
          percentage: 0,
          allPassed: false,
          timedOut: false,
          errorMessage: err instanceof Error ? err.message : String(err),
          durationMs: 0,
          cases: [],
        });
      }
    });
  }
}
