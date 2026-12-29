import {
  Component,
  ElementRef,
  HostListener,
  OnDestroy,
  ViewChild,
  effect,
  inject,
  input,
  output,
  signal,
  computed,
} from '@angular/core';
import { Router } from '@angular/router';
import { MonacoEditorComponent } from '../../../../shared/components/monaco-editor/monaco-editor.component';
import { JsSandboxService } from '../../services/js-sandbox.service';
import { JsProgressService } from '../../services/js-progress.service';
import { ExecutionMode, SandboxLogEntry } from '../../models/js-academy.models';

type EditorTab = 'js' | 'html' | 'css';
export const PLAYGROUND_TRANSFER_KEY = 'jsa_playground_transfer_v1';

@Component({
  selector: 'app-js-playground-runner',
  standalone: true,
  imports: [MonacoEditorComponent],
  templateUrl: './js-playground-runner.component.html',
  styleUrl: './js-playground-runner.component.scss',
})
export class JsPlaygroundRunnerComponent implements OnDestroy {
  @ViewChild('sandboxFrame') sandboxFrame?: ElementRef<HTMLIFrameElement>;

  readonly title = input<string>('Interactive Code Runner');
  readonly initialCode = input<string>('');
  readonly initialHtml = input<string>('');
  readonly initialCss = input<string>('');
  readonly mode = input<ExecutionMode>('js');
  readonly editorHeight = input<string>('240px');
  readonly autoRun = input<boolean>(false);
  readonly storageKey = input<string | null>(null);
  readonly workspace = input<boolean>(false);
  readonly layout = input<'split' | 'stacked'>('split');
  readonly lazy = input<boolean>(false);
  readonly showOpenInPlayground = input<boolean>(false);

  readonly codeChanged = output<string>();
  readonly htmlChanged = output<string>();
  readonly cssChanged = output<string>();

  private readonly sandbox = inject(JsSandboxService);
  private readonly progress = inject(JsProgressService);
  private readonly router = inject(Router);
  private readonly hostRef = inject(ElementRef<HTMLElement>);

  readonly code = signal('');
  readonly html = signal('');
  readonly css = signal('');
  readonly activeTab = signal<EditorTab>('js');
  readonly editorActive = signal<boolean>(true);

  readonly logs = signal<SandboxLogEntry[]>([]);
  readonly logFilter = signal<'all' | 'error'>('all');
  readonly status = signal<'idle' | 'running' | 'success' | 'error' | 'timeout' | 'stopped'>('idle');
  readonly durationMs = signal<number | null>(null);
  readonly copied = signal<boolean>(false);

  readonly errorCount = computed(() =>
    this.logs().filter((l) => l.level === 'error' || l.level === 'system' || l.level === 'warn').length
  );

  readonly filteredLogs = computed(() => {
    const f = this.logFilter();
    const list = this.logs();
    if (f === 'error') return list.filter((l) => l.level === 'error' || l.level === 'system' || l.level === 'warn');
    return list;
  });

  readonly lineCount = computed(() => {
    const text = this.currentEditorValue();
    return text ? text.split('\n').length : 1;
  });

  private activeRunId: string | null = null;
  private watchdog?: ReturnType<typeof setTimeout>;
  private autoRunTimer?: ReturnType<typeof setTimeout>;
  private copyTimer?: ReturnType<typeof setTimeout>;
  private lazyObserver?: IntersectionObserver;
  private lastInitSignature = '';

  constructor() {
    effect(() => {
      const incomingCode = this.initialCode();
      const incomingHtml = this.initialHtml();
      const incomingCss = this.initialCss();
      const m = this.mode();
      const key = this.storageKey();
      const isLazy = this.lazy();
      const sig = `${m}|${key ?? ''}|${isLazy}|${incomingCode}|${incomingHtml}|${incomingCss}`;
      if (sig === this.lastInitSignature) return;
      this.lastInitSignature = sig;

      const saved = key ? this.progress.getSavedSnippet(key) : undefined;
      const savedHtml = key ? this.progress.getSavedSnippet(`${key}:html`) : undefined;
      const savedCss = key ? this.progress.getSavedSnippet(`${key}:css`) : undefined;
      this.code.set(saved ?? incomingCode);
      this.html.set(savedHtml ?? incomingHtml);
      this.css.set(savedCss ?? incomingCss);
      this.activeTab.set('js');
      this.logs.set([]);
      this.status.set('idle');
      this.durationMs.set(null);

      // Lazy-initialize Monaco only when visible or explicitly clicked
      this.disconnectLazyObserver();
      if (isLazy) {
        this.editorActive.set(false);
        this.setupLazyObserver();
      } else {
        this.editorActive.set(true);
      }

      if (this.autoRunTimer) clearTimeout(this.autoRunTimer);
      if (this.autoRun()) {
        this.autoRunTimer = setTimeout(() => this.run(), 80);
      }
    });
  }

  activateEditor(): void {
    if (this.editorActive()) return;
    this.disconnectLazyObserver();
    this.editorActive.set(true);
  }

  openInPlayground(): void {
    const payload = {
      title: this.title(),
      code: this.code(),
      html: this.html(),
      css: this.css(),
      mode: this.mode(),
    };
    try {
      sessionStorage.setItem(PLAYGROUND_TRANSFER_KEY, JSON.stringify(payload));
      this.router.navigate(['/learn/javascript/playground'], {
        queryParams: { mode: 'sandbox', from: 'tutorial' },
      });
    } catch {
      // Safe fallback if sessionStorage is unavailable/blocked
      this.router.navigate(['/learn/javascript/playground'], {
        queryParams: { mode: 'sandbox' },
      });
    }
  }

  setTab(tab: EditorTab): void {
    this.activeTab.set(tab);
    this.activateEditor();
  }

  private setupLazyObserver(): void {
    if (typeof IntersectionObserver === 'undefined') {
      this.editorActive.set(true);
      return;
    }
    this.lazyObserver = new IntersectionObserver(
      (entries) => {
        if (entries.some((e) => e.isIntersecting)) {
          this.activateEditor();
        }
      },
      { rootMargin: '80px 0px', threshold: 0.01 }
    );
    this.lazyObserver.observe(this.hostRef.nativeElement);
  }

  private disconnectLazyObserver(): void {
    if (this.lazyObserver) {
      this.lazyObserver.disconnect();
      this.lazyObserver = undefined;
    }
  }

  onEditorValueChange(val: string): void {
    const tab = this.activeTab();
    const key = this.storageKey();
    if (tab === 'js') {
      this.code.set(val);
      this.codeChanged.emit(val);
      if (key) this.progress.saveSnippet(key, val);
    } else if (tab === 'html') {
      this.html.set(val);
      this.htmlChanged.emit(val);
      if (key) this.progress.saveSnippet(`${key}:html`, val);
    } else {
      this.css.set(val);
      this.cssChanged.emit(val);
      if (key) this.progress.saveSnippet(`${key}:css`, val);
    }
  }

  currentEditorValue(): string {
    const tab = this.activeTab();
    if (tab === 'html') return this.html();
    if (tab === 'css') return this.css();
    return this.code();
  }

  currentLanguage(): string {
    const tab = this.activeTab();
    if (tab === 'html') return 'html';
    if (tab === 'css') return 'css';
    return 'javascript';
  }

  run(): void {
    this.clearWatchdog();
    const iframe = this.sandboxFrame?.nativeElement;
    if (!iframe) return;

    const runId = `run-${Date.now()}-${Math.random().toString(36).slice(2, 8)}`;
    this.activeRunId = runId;
    this.logs.set([]);
    this.status.set('running');
    this.durationMs.set(null);
    this.progress.recordRun();

    const timeoutMs = 4000;
    this.watchdog = setTimeout(() => {
      if (this.activeRunId !== runId) return;
      this.activeRunId = null;
      this.status.set('timeout');
      this.logs.update((prev) => [
        ...prev,
        {
          level: 'system',
          message: `Execution stopped after ${timeoutMs}ms (infinite loop protection).`,
          timestampMs: timeoutMs,
        },
      ]);
      iframe.srcdoc = '';
    }, timeoutMs);

    iframe.srcdoc = this.sandbox.buildSrcdoc(
      {
        code: this.code(),
        html: this.html(),
        css: this.css(),
        mode: this.mode(),
      },
      runId
    );
  }

  stop(): void {
    this.clearWatchdog();
    this.activeRunId = null;
    if (this.sandboxFrame?.nativeElement) {
      this.sandboxFrame.nativeElement.srcdoc = '';
    }
    this.status.set('stopped');
    this.logs.update((prev) => [
      ...prev,
      { level: 'system', message: 'Execution stopped by user.', timestampMs: 0 },
    ]);
  }

  reset(): void {
    this.clearWatchdog();
    this.activeRunId = null;
    this.code.set(this.initialCode());
    this.html.set(this.initialHtml());
    this.css.set(this.initialCss());
    this.codeChanged.emit(this.initialCode());
    this.htmlChanged.emit(this.initialHtml());
    this.cssChanged.emit(this.initialCss());
    const key = this.storageKey();
    if (key) {
      this.progress.saveSnippet(key, this.initialCode());
      if (this.mode() === 'dom') {
        this.progress.saveSnippet(`${key}:html`, this.initialHtml());
        this.progress.saveSnippet(`${key}:css`, this.initialCss());
      }
    }
    this.logs.set([]);
    this.status.set('idle');
    this.durationMs.set(null);
    if (this.sandboxFrame?.nativeElement) {
      this.sandboxFrame.nativeElement.srcdoc = '';
    }
  }

  clearConsole(): void {
    this.logs.set([]);
    this.logFilter.set('all');
  }

  setLogFilter(filter: 'all' | 'error'): void {
    this.logFilter.set(filter);
  }

  async copyCode(): Promise<void> {
    try {
      await navigator.clipboard.writeText(this.currentEditorValue());
      this.copied.set(true);
      if (this.copyTimer) clearTimeout(this.copyTimer);
      this.copyTimer = setTimeout(() => this.copied.set(false), 1500);
    } catch {
      // Ignore clipboard failures
    }
  }

  @HostListener('window:message', ['$event'])
  onSandboxMessage(evt: MessageEvent): void {
    const iframe = this.sandboxFrame?.nativeElement;
    if (!iframe || evt.source !== iframe.contentWindow) return;
    const data = evt.data;
    if (!data || data.source !== 'jsa-sandbox' || data.runId !== this.activeRunId) return;

    if (data.type === 'log') {
      this.logs.update((prev) => [
        ...prev,
        {
          level: data.level,
          message: String(data.message ?? ''),
          timestampMs: Number(data.timestampMs ?? 0),
        },
      ]);
    } else if (data.type === 'error') {
      this.logs.update((prev) => [
        ...prev,
        {
          level: 'error',
          message: String(data.message ?? 'Runtime Error'),
          timestampMs: Number(data.timestampMs ?? 0),
        },
      ]);
      // Reflect async/unhandled errors accurately even after sync 'done'
      this.status.set('error');
    } else if (data.type === 'done') {
      this.clearWatchdog();
      this.durationMs.set(Number(data.durationMs ?? 0));
      const hasError = this.logs().some((l) => l.level === 'error');
      this.status.set(data.status === 'error' || hasError ? 'error' : 'success');
      // Keep activeRunId until the next run/stop/reset so async callbacks
      // (Promise microtasks, setTimeout macrotasks, and DOM event listeners)
      // continue streaming logs to Console Output without being dropped.
    }
  }

  private clearWatchdog(): void {
    if (this.watchdog) {
      clearTimeout(this.watchdog);
      this.watchdog = undefined;
    }
  }

  ngOnDestroy(): void {
    this.clearWatchdog();
    this.disconnectLazyObserver();
    if (this.autoRunTimer) clearTimeout(this.autoRunTimer);
    if (this.copyTimer) clearTimeout(this.copyTimer);
  }
}
