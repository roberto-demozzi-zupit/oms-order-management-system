import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-page-header',
  standalone: true,
  imports: [CommonModule, MatIconModule],
  template: `
    <div class="page-header">
      <div class="title-group">
        <mat-icon *ngIf="icon">{{ icon }}</mat-icon>
        <h1>{{ title }}</h1>
      </div>
      <ng-content></ng-content>
    </div>
  `,
  styles: [`
    .page-header { display: flex; align-items: center; justify-content: space-between; padding: 8px 0 16px; }
    .title-group { display: flex; align-items: center; gap: 12px; }
    h1 { margin: 0; font-size: 1.4rem; font-weight: 500; }
  `]
})
export class PageHeaderComponent {
  @Input() title = '';
  @Input() icon?: string;
}
