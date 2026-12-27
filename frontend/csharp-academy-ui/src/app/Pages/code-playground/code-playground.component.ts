import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { DEFAULT_CSHARP_SNIPPET } from '../../core/Constant/api.constants';
import { CodeExecutionResponse } from '../../core/Models/academy.models';
import { MonacoEditorComponent } from '../../shared/components/monaco-editor/monaco-editor.component';
import { OutputConsoleComponent } from '../../shared/components/output-console/output-console.component';

interface SampleProgram {
  id: string;
  label: string;
  code: string;
  stdin?: string;
}

@Component({
  selector: 'app-code-playground',
  standalone: true,
  imports: [FormsModule, MonacoEditorComponent, OutputConsoleComponent],
  template: `
    <div class="container-fluid px-3 px-lg-4 py-4">
      <div class="d-flex flex-wrap align-items-center justify-content-between gap-2 mb-3">
        <div>
          <h1 class="h4 fw-bold mb-0"><i class="bi bi-code-slash text-primary me-2"></i>C# Interactive Code Playground</h1>
          <p class="small text-muted mb-0">
            Powered by <strong>Monaco Editor</strong> &amp; isolated <strong>CSharpAcademy.Runner</strong> (.NET 8 real compilation).
          </p>
        </div>
        <span class="badge bg-success-subtle text-success rounded-pill px-3 py-2">
          <i class="bi bi-shield-lock-fill me-1"></i> Isolated Sandbox Architecture
        </span>
      </div>

      <!-- Toolbar -->
      <div class="csa-card p-2 px-3 mb-3 d-flex flex-wrap align-items-center justify-content-between gap-2">
        <div class="d-flex align-items-center gap-2">
          <label class="small fw-semibold text-muted mb-0" for="sampleSelect">Sample:</label>
          <select id="sampleSelect" class="form-select form-select-sm" style="width: 240px;" (change)="onSelectSample($event)">
            @for (s of samples; track s.id) {
              <option [value]="s.id">{{ s.label }}</option>
            }
          </select>
        </div>

        <div class="d-flex flex-wrap gap-2">
          <button type="button" class="btn btn-sm btn-outline-secondary" (click)="copyCode()">
            <i class="bi" [class.bi-clipboard]="!copied()" [class.bi-check2]="copied()"></i>
            {{ copied() ? 'Copied!' : 'Copy' }}
          </button>
          <button type="button" class="btn btn-sm btn-outline-secondary" (click)="resetCode()">
            <i class="bi bi-arrow-counterclockwise me-1"></i>Reset
          </button>
          <button type="button" class="btn btn-sm csa-btn-brand px-3" [disabled]="running()" (click)="runCode()">
            @if (running()) {
              <span class="spinner-border spinner-border-sm me-1"></span>Running...
            } @else {
              <i class="bi bi-play-fill me-1"></i>Run Code
            }
          </button>
        </div>
      </div>

      <div class="row g-3">
        <div class="col-lg-7">
          <app-monaco-editor
            [value]="code()"
            language="csharp"
            height="480px"
            (valueChange)="code.set($event)"
            (runShortcut)="runCode()" />
          <div class="small text-muted mt-1">
            Tip: Press <kbd>Ctrl</kbd> + <kbd>Enter</kbd> inside editor to run instantly.
          </div>
        </div>

        <div class="col-lg-5 d-flex flex-column gap-3">
          <div class="csa-card p-3">
            <label class="small fw-semibold mb-1" for="stdinBox">
              <i class="bi bi-keyboard me-1"></i>Standard Input (stdin) for <code>Console.ReadLine()</code>
            </label>
            <textarea id="stdinBox"
                      rows="3"
                      class="form-control form-control-sm font-mono"
                      placeholder="Optional input lines..."
                      [(ngModel)]="stdin"></textarea>
          </div>

          <app-output-console [result]="result()" [loading]="running()" />

          <div class="csa-card p-3 small">
            <div class="fw-semibold mb-1"><i class="bi bi-shield-check text-success me-1"></i>Security Controls</div>
            <ul class="mb-0 ps-3 text-muted">
              <li>Main API kabhi user code execute nahi karta.</li>
              <li>Separate Runner service with timeout, concurrency &amp; output caps.</li>
              <li>Docker deployment: no network, non-root, read-only rootfs, CPU/RAM/PID limits.</li>
            </ul>
          </div>
        </div>
      </div>
    </div>
  `,
})
export class CodePlaygroundComponent implements OnInit {
  private readonly api = inject(AcademyApiService);

  readonly samples: SampleProgram[] = [
    {
      id: 'hello',
      label: '1. Hello World (Traditional Main)',
      code: DEFAULT_CSHARP_SNIPPET,
    },
    {
      id: 'toplevel',
      label: '2. Top-Level Statements (C# 9+)',
      code: `using System;

string learner = "Ashok";
Console.WriteLine($"Namaste {learner}! Modern C# Top-Level Statements work!");`,
    },
    {
      id: 'readline',
      label: '3. Console.ReadLine() Demo',
      stdin: 'Mumbai',
      code: `using System;

class Program
{
    static void Main()
    {
        string? city = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(city)) city = "Delhi";
        Console.WriteLine($"Welcome developer from {city}!");
    }
}`,
    },
    {
      id: 'error',
      label: '4. Intentional Compile Error (CS1002)',
      code: `using System;

class Program
{
    static void Main()
    {
        // Semicolon missing — click Run to see real compiler error + Hinglish hint!
        Console.WriteLine("Missing semicolon test")
    }
}`,
    },
    {
      id: 'oop',
      label: '5. Employee Class Real-World Example',
      code: `using System;

class Employee
{
    public string FullName { get; set; } = "";
    public string Department { get; set; } = "";
    public decimal Salary { get; set; }

    public void PrintSummary()
    {
        Console.WriteLine($"{FullName} | {Department} | Rs. {Salary:N2}");
    }
}

class Program
{
    static void Main()
    {
        var emp = new Employee { FullName = "Priya Verma", Department = "Engineering", Salary = 75000m };
        emp.PrintSummary();
    }
}`,
    },
  ];

  readonly code = signal(DEFAULT_CSHARP_SNIPPET);
  readonly result = signal<CodeExecutionResponse | null>(null);
  readonly running = signal(false);
  readonly copied = signal(false);
  stdin = '';
  private currentDefault = DEFAULT_CSHARP_SNIPPET;

  ngOnInit(): void {
    const incoming = this.api.pendingPlaygroundCode();
    if (incoming) {
      this.code.set(incoming);
      this.currentDefault = incoming;
      this.api.pendingPlaygroundCode.set(null);
    }
  }

  onSelectSample(event: Event): void {
    const id = (event.target as HTMLSelectElement).value;
    const found = this.samples.find((s) => s.id === id);
    if (found) {
      this.code.set(found.code);
      this.currentDefault = found.code;
      this.stdin = found.stdin ?? '';
      this.result.set(null);
    }
  }

  runCode(): void {
    if (this.running()) return;
    this.running.set(true);
    this.api.executeCode(this.code(), this.stdin).subscribe({
      next: (res) => {
        this.result.set(res);
        this.running.set(false);
      },
      error: (err) => {
        this.result.set({
          status: 'RunnerUnavailable',
          standardOutput: '',
          standardError: err?.error?.message ?? 'API unreachable (http://localhost:5080). Start CSharpAcademy.API first.',
          compilerErrors: [],
          exitCode: -1,
          executionTimeMs: 0,
          isSuccess: false,
          friendlyHintHinglish: 'Backend API start karein aur dobara Run Code click karein.',
        });
        this.running.set(false);
      },
    });
  }

  resetCode(): void {
    this.code.set(this.currentDefault);
    this.result.set(null);
  }

  copyCode(): void {
    navigator.clipboard.writeText(this.code());
    this.copied.set(true);
    setTimeout(() => this.copied.set(false), 1800);
  }
}
