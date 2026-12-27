import {
  AfterViewInit,
  Component,
  ElementRef,
  OnDestroy,
  ViewChild,
  effect,
  inject,
  input,
  output,
} from '@angular/core';
import { ThemeService } from '../../../core/Services/theme.service';

interface MonacoAmdLoader {
  (deps: string[], cb: () => void): void;
  config: (cfg: Record<string, unknown>) => void;
}

interface MonacoWindow extends Window {
  require?: MonacoAmdLoader;
  MonacoEnvironment?: {
    baseUrl?: string;
    getWorkerUrl?: (workerId: string, label: string) => string;
  };
  monaco?: {
    editor: {
      create: (container: HTMLElement, options: Record<string, unknown>) => MonacoEditorInstance;
      setTheme: (theme: string) => void;
    };
    KeyMod: { CtrlCmd: number };
    KeyCode: { Enter: number };
  };
  __csaMonacoLoading?: Promise<void>;
}

interface MonacoEditorInstance {
  getValue: () => string;
  setValue: (v: string) => void;
  updateOptions: (opts: Record<string, unknown>) => void;
  onDidChangeModelContent: (cb: () => void) => { dispose: () => void };
  addCommand: (keybinding: number, handler: () => void) => void;
  layout: () => void;
  dispose: () => void;
}

@Component({
  selector: 'app-monaco-editor',
  standalone: true,
  template: `
    <div class="monaco-wrapper" [style.height]="height()">
      <div #editorHost class="monaco-host"></div>
    </div>
  `,
  styles: [
    `
      .monaco-wrapper {
        width: 100%;
        border-radius: 10px;
        overflow: hidden;
        border: 1px solid var(--csa-border);
      }
      .monaco-host {
        width: 100%;
        height: 100%;
      }
    `,
  ],
})
export class MonacoEditorComponent implements AfterViewInit, OnDestroy {
  @ViewChild('editorHost', { static: true }) host!: ElementRef<HTMLDivElement>;

  readonly value = input<string>('');
  readonly language = input<string>('csharp');
  readonly height = input<string>('320px');
  readonly readOnly = input<boolean>(false);

  readonly valueChange = output<string>();
  readonly runShortcut = output<void>();

  private readonly themeService = inject(ThemeService);
  private editor?: MonacoEditorInstance;
  private subscription?: { dispose: () => void };
  private internalUpdate = false;
  private resizeObserver?: ResizeObserver;

  constructor() {
    // Sync external value updates into Monaco editor
    effect(() => {
      const incoming = this.value();
      if (this.editor && !this.internalUpdate && this.editor.getValue() !== incoming) {
        this.internalUpdate = true;
        this.editor.setValue(incoming);
        this.internalUpdate = false;
      }
    });

    // Sync light/dark theme with Monaco
    effect(() => {
      const t = this.themeService.theme();
      const win = window as MonacoWindow;
      if (win.monaco) {
        win.monaco.editor.setTheme(t === 'dark' ? 'vs-dark' : 'vs');
      }
    });

    effect(() => {
      const ro = this.readOnly();
      this.editor?.updateOptions({ readOnly: ro });
    });
  }

  async ngAfterViewInit(): Promise<void> {
    await this.loadMonaco();
    const win = window as MonacoWindow;
    if (!win.monaco) return;

    this.editor = win.monaco.editor.create(this.host.nativeElement, {
      value: this.value(),
      language: this.language(),
      theme: this.themeService.theme() === 'dark' ? 'vs-dark' : 'vs',
      automaticLayout: true,
      autoIndent: 'full',
      bracketPairColorization: { enabled: true },
      fontFamily: "'JetBrains Mono', 'Cascadia Code', Consolas, monospace",
      fontSize: 14,
      lineNumbers: 'on',
      minimap: { enabled: false },
      padding: { top: 12, bottom: 12 },
      readOnly: this.readOnly(),
      roundedSelection: true,
      scrollBeyondLastLine: false,
      tabSize: 4,
    });

    this.subscription = this.editor.onDidChangeModelContent(() => {
      if (this.internalUpdate || !this.editor) return;
      this.internalUpdate = true;
      this.valueChange.emit(this.editor.getValue());
      this.internalUpdate = false;
    });

    // Ctrl+Enter / Cmd+Enter runs code
    this.editor.addCommand(win.monaco.KeyMod.CtrlCmd | win.monaco.KeyCode.Enter, () => {
      this.runShortcut.emit();
    });

    this.resizeObserver = new ResizeObserver(() => this.editor?.layout());
    this.resizeObserver.observe(this.host.nativeElement);
  }

  ngOnDestroy(): void {
    this.resizeObserver?.disconnect();
    this.subscription?.dispose();
    this.editor?.dispose();
  }

  private loadMonaco(): Promise<void> {
    const win = window as MonacoWindow;
    if (win.monaco) return Promise.resolve();
    if (win.__csaMonacoLoading) return win.__csaMonacoLoading;

    win.__csaMonacoLoading = new Promise<void>((resolve, reject) => {
      const onAmdReady = () => {
        const amdRequire = win.require;
        if (!amdRequire || typeof amdRequire.config !== 'function') {
          reject(new Error('Monaco AMD loader (window.require.config) not available.'));
          return;
        }
        win.MonacoEnvironment = {
          baseUrl: `${window.location.origin}/assets/monaco/`,
          getWorkerUrl: () =>
            `data:text/javascript;charset=utf-8,${encodeURIComponent(
              `self.MonacoEnvironment = { baseUrl: '${window.location.origin}/assets/monaco/' }; importScripts('${window.location.origin}/assets/monaco/vs/base/worker/workerMain.js');`
            )}`,
        };
        amdRequire.config({ paths: { vs: `${window.location.origin}/assets/monaco/vs` } });
        amdRequire(['vs/editor/editor.main'], () => resolve());
      };

      if (win.require && typeof win.require.config === 'function') {
        onAmdReady();
        return;
      }

      const script = document.createElement('script');
      script.src = `${window.location.origin}/assets/monaco/vs/loader.js`;
      script.async = true;
      script.onload = onAmdReady;
      script.onerror = (err) => reject(err);
      document.body.appendChild(script);
    });

    return win.__csaMonacoLoading;
  }
}
