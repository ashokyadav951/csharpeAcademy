import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { JsCurriculumService } from '../../services/js-curriculum.service';
import { JsProgressService } from '../../services/js-progress.service';

@Component({
  selector: 'app-js-progress',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './js-progress.component.html',
  styleUrl: './js-progress.component.scss',
})
export class JsProgressComponent implements OnInit {
  readonly curriculum = inject(JsCurriculumService);
  readonly progress = inject(JsProgressService);

  ngOnInit(): void {
    this.curriculum.ensureCatalog().catch(() => {});
  }

  readonly statusMsg = signal<string | null>(null);

  readonly completionPct = computed(() => {
    const total = this.curriculum.totalPublishedLessons();
    if (!total) return 0;
    return Math.round((this.progress.completedLessons().length / total) * 100);
  });

  readonly attemptRows = computed(() => {
    const map = this.progress.quizAttempts();
    return Object.values(map).sort((a, b) => b.completedAt.localeCompare(a.completedAt));
  });

  downloadBackup(): void {
    const blob = new Blob([this.progress.exportBackupJson()], { type: 'application/json' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `js-academy-progress-${new Date().toISOString().slice(0, 10)}.json`;
    a.click();
    URL.revokeObjectURL(url);
    this.statusMsg.set('Backup JSON downloaded successfully.');
  }

  onImportFile(evt: Event): void {
    const input = evt.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    const reader = new FileReader();
    reader.onload = () => {
      const ok = this.progress.importBackupJson(String(reader.result ?? ''));
      this.statusMsg.set(ok ? 'Progress backup restored!' : 'Invalid backup JSON file.');
    };
    reader.readAsText(file);
    input.value = '';
  }

  resetProgress(): void {
    this.progress.resetAll();
    this.statusMsg.set('Local learning progress reset.');
  }
}
