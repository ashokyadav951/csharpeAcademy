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
  signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ThemeService } from '../../../core/Services/theme.service';

interface MonacoAmdLoader {
  (deps: string[], cb: () => void): void;
  config: (cfg: Record<string, unknown>) => void;
}

interface MonacoModel {
  id: string;
  dispose?: () => void;
}

interface MonacoEditorInstance {
  getValue: () => string;
  setValue: (v: string) => void;
  getModel: () => MonacoModel | null;
  updateOptions: (opts: Record<string, unknown>) => void;
  onDidChangeModelContent: (cb: () => void) => { dispose: () => void };
  addCommand: (keybinding: number, handler: () => void) => void;
  layout: () => void;
  dispose: () => void;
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
      setModelLanguage: (model: MonacoModel, languageId: string) => void;
    };
    KeyMod: { CtrlCmd: number };
    KeyCode: { Enter: number };
  };
  __csaMonacoLoading?: Promise<void>;
}

@Component({
  selector: 'app-monaco-editor',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './monaco-editor.component.html',
  styles: [
    `
      .monaco-wrapper {
        width: 100%;
        border-radius: 10px;
        overflow: hidden;
        border: 1px solid var(--csa-border);
        background: var(--csa-surface);
      }
      .monaco-host {
        width: 100%;
        height: 100%;
      }
      .monaco-fallback {
        width: 100%;
        height: 100%;
        border: 0;
        padding: 0.75rem 1rem;
        font-family: 'JetBrains Mono', 'Cascadia Code', Consolas, monospace;
        font-size: 13.5px;
        line-height: 1.55;
        resize: none;
        background: var(--csa-code-bg);
        color: var(--csa-code-text);
        outline: none;
      }
    `,
  ],
})
export class MonacoEditorComponent implements AfterViewInit, OnDestroy {
  @ViewChild('editorHost') host?: ElementRef<HTMLDivElement>;

  readonly value = input<string>('');
  readonly language = input<string>('csharp');
  readonly height = input<string>('320px');
  readonly readOnly = input<boolean>(false);
  readonly tabSize = input<number>(4);

  readonly valueChange = output<string>();
  readonly runShortcut = output<void>();

  readonly fallbackMode = signal(false);

  private readonly themeService = inject(ThemeService);
  private editor?: MonacoEditorInstance;
  private subscription?: { dispose: () => void };
  private internalUpdate = false;
  private resizeObserver?: ResizeObserver;
  private destroyed = false;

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

    // Sync language dynamically when switching C# / JS / HTML / CSS tabs
    effect(() => {
      const lang = this.language();
      const win = window as MonacoWindow;
      const model = this.editor?.getModel();
      if (win.monaco && model) {
        win.monaco.editor.setModelLanguage(model, lang);
      }
    });

    // Sync tabSize dynamically
    effect(() => {
      const ts = this.tabSize();
      this.editor?.updateOptions({ tabSize: ts });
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
    try {
      await this.loadMonaco();
      const win = window as MonacoWindow;
      // Guard against component destruction while Monaco AMD bundle was loading
      if (this.destroyed || this.editor) return;
      if (!win.monaco || !this.host?.nativeElement) {
        this.fallbackMode.set(true);
        return;
      }

      this.editor = win.monaco.editor.create(this.host.nativeElement, {
        value: this.value(),
        language: this.language(),
        theme: this.themeService.theme() === 'dark' ? 'vs-dark' : 'vs',
        automaticLayout: false,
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
        tabSize: this.tabSize(),
        wordWrap: 'on',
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

      this.resizeObserver = new ResizeObserver(() => {
        if (!this.destroyed) this.editor?.layout();
      });
      this.resizeObserver.observe(this.host.nativeElement);
    } catch {
      if (!this.destroyed) this.fallbackMode.set(true);
    }
  }

  onFallbackInput(next: string): void {
    this.valueChange.emit(next);
  }

  onFallbackKeydown(evt: KeyboardEvent): void {
    if ((evt.ctrlKey || evt.metaKey) && evt.key === 'Enter') {
      evt.preventDefault();
      this.runShortcut.emit();
    }
  }

  ngOnDestroy(): void {
    this.destroyed = true;
    this.resizeObserver?.disconnect();
    this.resizeObserver = undefined;
    this.subscription?.dispose();
    this.subscription = undefined;
    const model = this.editor?.getModel();
    this.editor?.dispose();
    this.editor = undefined;
    model?.dispose?.();
  }

  private loadMonaco(): Promise<void> {
    const win = window as MonacoWindow;
    if (win.monaco) return Promise.resolve();
    if (win.__csaMonacoLoading) return win.__csaMonacoLoading;

    const monacoBase = new URL('assets/monaco/', document.baseURI).href;
    const vsBase = new URL('assets/monaco/vs', document.baseURI).href;

    win.__csaMonacoLoading = new Promise<void>((resolve, reject) => {
      const onAmdReady = () => {
        const amdRequire = win.require;
        if (!amdRequire || typeof amdRequire.config !== 'function') {
          reject(new Error('Monaco AMD loader (window.require.config) not available.'));
          return;
        }
        win.MonacoEnvironment = {
          baseUrl: monacoBase,
          getWorkerUrl: () =>
            `data:text/javascript;charset=utf-8,${encodeURIComponent(
              `self.MonacoEnvironment = { baseUrl: '${monacoBase}' }; importScripts('${vsBase}/base/worker/workerMain.js');`
            )}`,
        };
        amdRequire.config({ paths: { vs: vsBase } });
        amdRequire(['vs/editor/editor.main'], () => resolve());
      };

      if (win.require && typeof win.require.config === 'function') {
        onAmdReady();
        return;
      }

      const script = document.createElement('script');
      script.src = `${vsBase}/loader.js`;
      script.async = true;
      script.onload = onAmdReady;
      script.onerror = (err) => reject(err);
      document.body.appendChild(script);
    });

    return win.__csaMonacoLoading;
  }
}
