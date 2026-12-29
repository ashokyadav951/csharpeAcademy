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
  templateUrl: './code-playground.component.html',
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
