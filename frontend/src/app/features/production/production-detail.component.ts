import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { ProductionApiService } from '../../core/services/production-api.service';
import { ProductionOrder, WindowItem } from '../../core/models/production.model';
import { NotificationService } from '../../shared/services/notification.service';
import { QrImageComponent } from '../../shared/components/qr-image.component';

@Component({
  selector: 'app-production-detail',
  imports: [
    RouterLink,
    ReactiveFormsModule,
    MatCardModule,
    MatTableModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    QrImageComponent
  ],
  templateUrl: './production-detail.component.html',
  styleUrl: './production-detail.component.scss'
})
export class ProductionDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(ProductionApiService);
  private readonly fb = inject(FormBuilder);
  private readonly notifications = inject(NotificationService);
  protected readonly order = signal<ProductionOrder | null>(null);
  protected readonly windows = signal<WindowItem[]>([]);
  protected readonly columns = ['windowSequence', 'publicId', 'statusCode', 'currentStationName', 'qr'];

  readonly batchForm = this.fb.nonNullable.group({
    count: [1, [Validators.required, Validators.min(1)]]
  });

  protected readonly pendingToRegister = computed(() => {
    const o = this.order();
    if (!o) return 0;
    return Math.max(0, o.plannedWindowCount - o.actualWindowCount);
  });

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.load(id);
  }

  private load(id: number): void {
    this.api.getOrder(id).subscribe((res) => this.order.set(res.data));
    this.api.getWindows(id).subscribe((res) => this.windows.set(res.data));
  }

  registerWindows(count?: number): void {
    const order = this.order();
    const qty = count ?? this.batchForm.value.count!;
    if (!order || qty < 1) return;

    const pending = this.pendingToRegister();
    if (qty > pending) {
      this.notifications.error(`Solo puedes registrar ${pending} ventana(s) más en esta orden.`);
      return;
    }

    this.api.createWindows(order.id, qty).subscribe({
      next: (res) => {
        this.notifications.success(`${res.data.length} ventana(s) registrada(s).`);
        this.load(order.id);
      }
    });
  }

  registerAllPending(): void {
    const pending = this.pendingToRegister();
    if (pending > 0) {
      this.registerWindows(pending);
    }
  }
}
