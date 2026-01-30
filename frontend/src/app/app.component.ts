import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet],
  template: `
    <div class="app">
      <header>
        <h1>半導體測試檔案分析系統</h1>
      </header>
      <main>
        <router-outlet />
      </main>
    </div>
  `,
  styles: [`
    .app {
      min-height: 100vh;
    }
    header {
      padding: 1rem 2rem;
      background: #1a1a2e;
      color: #eee;
    }
    header h1 {
      margin: 0;
      font-size: 1.25rem;
    }
    main {
      padding: 2rem;
    }
  `],
})
export class AppComponent {}
