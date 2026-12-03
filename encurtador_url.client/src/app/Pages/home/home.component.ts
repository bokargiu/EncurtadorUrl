import { CommonModule } from '@angular/common';
import { Component, ViewChild, effect, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { UrlService } from '../../Services/url.service';
import { AuthService } from '../../Services/auth.service';
import { UrlPanelComponent } from '../url-panel/url-panel.component';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, FormsModule, UrlPanelComponent],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent {
  url: string = '';
  shortUrl: string = '';
  error: string = '';
  limitReached = false;
  count = 0;

  @ViewChild(UrlPanelComponent) panel?: UrlPanelComponent;

  private urlService = inject(UrlService);
  authService = inject(AuthService);

  constructor() {
    // Atualiza o status do limite sempre que o usuário entra ou sai
    effect(() => {
      if (this.authService.isLoggedIn()) {
        this.loadStatus();
      } else {
        this.limitReached = false;
        this.count = 0;
      }
    });
  }

  loadStatus() {
    this.urlService.status().subscribe({
      next: (res) => {
        this.count = res.count;
        this.limitReached = res.limitReached;
      },
      error: () => { }
    });
  }

  sendUrl() {
    if (this.limitReached) return;
    this.error = '';
    this.urlService.post(this.url).subscribe({
      next: (response) => {
        this.shortUrl = response.url;
        this.loadStatus();
        this.panel?.reload();
      },
      error: (err: HttpErrorResponse) => {
        if (err.status === 403 && err.error?.limitReached) {
          this.limitReached = true;
        } else if (err.status === 401) {
          this.error = err.error?.message ?? 'Sua sessão expirou. Faça login novamente.';
          this.authService.logout();
        } else {
          this.error = 'Erro ao encurtar a URL.';
        }
      }
    });
  }
}
