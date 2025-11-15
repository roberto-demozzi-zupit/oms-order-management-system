import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private dark = false;

  isDark(): boolean {
    return this.dark;
  }

  toggle(): void {
    this.dark = !this.dark;
    const body = document.body;
    if (this.dark) {
      body.classList.add('dark-theme');
    } else {
      body.classList.remove('dark-theme');
    }
  }
}
