import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-loading-spinner',
  standalone: true,
  imports: [CommonModule, MatProgressSpinnerModule],
  template: `
    <div class="spinner-wrapper" *ngIf="visible">
      <mat-progress-spinner [diameter]="size" mode="indeterminate"></mat-progress-spinner>
    </div>
  `,
  styles: [`
    .spinner-wrapper { display: flex; justify-content: center; align-items: center; padding: 24px; }
  `]
})
export class LoadingSpinnerComponent {
  @Input() visible = false;
  @Input() size = 48;
}
