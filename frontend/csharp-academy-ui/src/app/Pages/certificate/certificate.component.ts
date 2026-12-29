import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AcademyApiService } from '../../core/Services/academy-api.service';
import { OverallProgress } from '../../core/Models/academy.models';

@Component({
  selector: 'app-certificate',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './certificate.component.html',
})
export class CertificateComponent implements OnInit {
  private readonly api = inject(AcademyApiService);
  readonly progress = signal<OverallProgress | null>(null);
  learnerName = 'C# Developer';

  ngOnInit(): void {
    this.api.getProgress().subscribe({ next: (p) => this.progress.set(p) });
  }

  print(): void {
    window.print();
  }
}
