import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-not-found',
  standalone: true,
  imports: [RouterLink],
  template: `
    <main class="page">
      <section class="container card">
        <span class="badge red">404</span>
        <h1 class="section-title">Page not found</h1>
        <p class="section-subtitle">The page you are looking for does not exist.</p>
        <a routerLink="/" class="btn btn-primary">Go Home</a>
      </section>
    </main>
  `
})
export class NotFoundComponent {
}
