import { Component, effect, inject, input, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ProductionApiService } from '../../core/services/production-api.service';

@Component({
  selector: 'app-qr-image',
  template: `@if (src()) { <img [src]="src()" [width]="size()" [height]="size()" alt="QR" /> }`,
  standalone: true
})
export class QrImageComponent {
  readonly publicId = input.required<string>();
  readonly size = input(64);

  private readonly http = inject(HttpClient);
  private readonly api = inject(ProductionApiService);
  protected readonly src = signal<string | null>(null);

  constructor() {
    effect(() => {
      const id = this.publicId();
      this.http.get(this.api.getQrUrl(id), { responseType: 'blob' }).subscribe((blob) => {
        const url = URL.createObjectURL(blob);
        this.src.set(url);
      });
    });
  }
}
