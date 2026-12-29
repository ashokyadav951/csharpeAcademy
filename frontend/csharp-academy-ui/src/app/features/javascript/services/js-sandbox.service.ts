import { Injectable } from '@angular/core';
import { ExecutionMode, SandboxLogEntry, SandboxRunResult } from '../models/js-academy.models';

export interface SandboxExecutionRequest {
  code: string;
  html?: string;
  css?: string;
  mode: ExecutionMode;
  timeoutMs?: number;
}

@Injectable({ providedIn: 'root' })
export class JsSandboxService {
  /**
   * Generates a strictly isolated srcdoc document for <iframe sandbox="allow-scripts">
   * WITHOUT allow-same-origin so learner code can NEVER read parent cookies, localStorage, or DOM.
   */
  buildSrcdoc(request: SandboxExecutionRequest, runId: string): string {
    const safeCss = (request.css ?? '').replace(/<\/style/gi, '<\\/style');
    const safeHtml = request.mode === 'dom' ? (request.html ?? '') : '';
    // Escape </script so learner JS strings (e.g. XSS demos) never break out of the inline <script> tag.
    const safeUserCode = JSON.stringify(request.code ?? '')
      .replace(/<\/(script)/gi, '<\\/$1')
      .replace(/<!--/g, '\\u003C!--');
    const safeRunId = JSON.stringify(runId);

    return `<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8" />
<meta http-equiv="Content-Security-Policy" content="default-src 'none'; script-src 'unsafe-inline' 'unsafe-eval'; style-src 'unsafe-inline'; img-src data: blob:;" />
<style>${safeCss}</style>
</head>
<body>
${safeHtml}
<script>
(function() {
  const RUN_ID = ${safeRunId};
  const startTime = performance.now();

  function formatArg(val, seen) {
    if (val === undefined) return 'undefined';
    if (val === null) return 'null';
    if (typeof val === 'string') return val;
    if (typeof val === 'number' || typeof val === 'boolean' || typeof val === 'bigint') return String(val);
    if (typeof val === 'symbol') return val.toString();
    if (typeof val === 'function') return '[Function: ' + (val.name || 'anonymous') + ']';
    if (val instanceof Error) return val.name + ': ' + val.message;
    try {
      const cache = seen || new WeakSet();
      return JSON.stringify(val, function(k, v) {
        if (typeof v === 'object' && v !== null) {
          if (cache.has(v)) return '[Circular]';
          cache.add(v);
        }
        if (typeof v === 'bigint') return v.toString() + 'n';
        if (v === undefined) return 'undefined';
        return v;
      }, 2);
    } catch (e) {
      return Object.prototype.toString.call(val);
    }
  }

  function post(type, payload) {
    window.parent.postMessage(Object.assign({
      source: 'jsa-sandbox',
      runId: RUN_ID,
      type: type,
      timestampMs: Math.round(performance.now() - startTime)
    }, payload), '*');
  }

  ['log', 'info', 'warn', 'error'].forEach(function(level) {
    const orig = console[level];
    console[level] = function() {
      const parts = Array.prototype.slice.call(arguments).map(function(a) { return formatArg(a); });
      post('log', { level: level, message: parts.join(' ') });
      if (orig && orig.apply) {
        try { orig.apply(console, arguments); } catch (_) {}
      }
    };
  });

  console.table = function(data) {
    post('log', { level: 'table', message: formatArg(data) });
  };

  window.addEventListener('error', function(evt) {
    const loc = evt.lineno ? ' (line ' + evt.lineno + ')' : '';
    post('error', { message: (evt.message || 'Runtime Error') + loc });
  });

  window.addEventListener('unhandledrejection', function(evt) {
    const reason = evt.reason instanceof Error ? evt.reason.name + ': ' + evt.reason.message : formatArg(evt.reason);
    post('error', { message: 'Unhandled Promise Rejection: ' + reason });
  });

  try {
    const userSource = ${safeUserCode};
    const fn = new Function(userSource);
    const result = fn();
    if (result && typeof result.then === 'function') {
      result.then(function() {
        post('done', { status: 'success', durationMs: Math.round(performance.now() - startTime) });
      }).catch(function(err) {
        const msg = err instanceof Error ? err.name + ': ' + err.message : formatArg(err);
        post('error', { message: msg });
        post('done', { status: 'error', durationMs: Math.round(performance.now() - startTime) });
      });
    } else {
      post('done', { status: 'success', durationMs: Math.round(performance.now() - startTime) });
    }
  } catch (err) {
    const msg = err instanceof Error ? err.name + ': ' + err.message : formatArg(err);
    post('error', { message: msg });
    post('done', { status: 'error', durationMs: Math.round(performance.now() - startTime) });
  }
})();
</script>
</body>
</html>`;
  }

  /**
   * Headless helper used for automated Exercise grading (creates a temporary hidden sandboxed iframe).
   */
  runHeadless(request: SandboxExecutionRequest): Promise<SandboxRunResult> {
    const runId = `headless-${Date.now()}-${Math.random().toString(36).slice(2, 8)}`;
    const timeoutMs = request.timeoutMs ?? 3500;
    const logs: SandboxLogEntry[] = [];
    let errorMessage: string | undefined;
    let settled = false;
    let asyncSettleTimer: ReturnType<typeof setTimeout> | undefined;

    return new Promise<SandboxRunResult>((resolve) => {
      const iframe = document.createElement('iframe');
      iframe.setAttribute('sandbox', 'allow-scripts');
      iframe.style.position = 'fixed';
      iframe.style.width = '0';
      iframe.style.height = '0';
      iframe.style.border = '0';
      iframe.style.visibility = 'hidden';
      iframe.setAttribute('aria-hidden', 'true');

      const cleanup = () => {
        clearTimeout(timer);
        if (asyncSettleTimer) clearTimeout(asyncSettleTimer);
        window.removeEventListener('message', onMessage);
        iframe.remove();
      };

      const finish = (status: SandboxRunResult['status'], durationMs: number) => {
        if (settled) return;
        settled = true;
        cleanup();
        const stdoutText = logs
          .filter((l) => l.level !== 'table' && l.level !== 'system')
          .map((l) => l.message)
          .join('\n')
          .trim();
        resolve({ runId, status, logs, errorMessage, durationMs, stdoutText });
      };

      const onMessage = (evt: MessageEvent) => {
        if (evt.source !== iframe.contentWindow) return;
        const data = evt.data;
        if (!data || data.source !== 'jsa-sandbox' || data.runId !== runId) return;
        if (data.type === 'log') {
          logs.push({
            level: data.level,
            message: String(data.message ?? ''),
            timestampMs: Number(data.timestampMs ?? 0),
          });
        } else if (data.type === 'error') {
          errorMessage = String(data.message ?? 'Runtime error');
          logs.push({
            level: 'error',
            message: errorMessage,
            timestampMs: Number(data.timestampMs ?? 0),
          });
        } else if (data.type === 'done') {
          if (data.status === 'error') {
            finish('error', Number(data.durationMs ?? 0));
          } else {
            // Brief settle window so microtasks (Promise.then, MutationObserver) and short timers
            // flush before the hidden grading iframe is removed.
            const durationMs = Number(data.durationMs ?? 0);
            if (asyncSettleTimer) clearTimeout(asyncSettleTimer);
            asyncSettleTimer = setTimeout(() => {
              finish(errorMessage ? 'error' : 'success', durationMs);
            }, 250);
          }
        }
      };

      const timer = setTimeout(() => {
        errorMessage = `Execution stopped after ${timeoutMs}ms (possible infinite loop).`;
        logs.push({ level: 'system', message: errorMessage, timestampMs: timeoutMs });
        finish('timeout', timeoutMs);
      }, timeoutMs);

      window.addEventListener('message', onMessage);
      document.body.appendChild(iframe);
      iframe.srcdoc = this.buildSrcdoc(request, runId);
    });
  }

  /**
   * Normalizes console output for forgiving exercise grading (CRLF -> LF, trimmed lines).
   */
  normalizeOutput(text: string): string {
    return (text ?? '')
      .replace(/\r\n/g, '\n')
      .split('\n')
      .map((line) => line.trimEnd())
      .join('\n')
      .trim();
  }
}
