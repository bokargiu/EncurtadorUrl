import { Component, EventEmitter, OnInit, Output, inject } from '@angular/core';
import { UrlService } from '../../Services/url.service';

@Component({
  selector: 'app-url-panel',
  standalone: true,
  imports: [],
  templateUrl: './url-panel.component.html',
  styleUrl: './url-panel.component.scss'
})
export class UrlPanelComponent implements OnInit {
  @Output() deleted = new EventEmitter<void>();

  urls: { originalUrl: string; code: string }[] = [];
  loading = false;
  error = '';
  readonly origin = window.location.origin;

  private urlService = inject(UrlService);

  ngOnInit() {
    this.reload();
  }

  reload() {
    this.loading = true;
    this.urlService.getAll().subscribe({
      next: (urls) => { this.urls = urls; this.loading = false; },
      error: () => { this.error = 'Erro ao carregar suas URLs.'; this.loading = false; }
    });
  }

  remove(code: string) {
    if (!confirm('Excluir esta URL encurtada?')) return;
    this.error = '';
    this.urlService.delete(code).subscribe({
      next: () => {
        this.urls = this.urls.filter(u => u.code !== code);
        this.deleted.emit();
      },
      error: () => { this.error = 'Erro ao excluir a URL.'; }
    });
  }
}
