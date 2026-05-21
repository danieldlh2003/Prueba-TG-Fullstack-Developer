import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { ProductionApiService } from '../../core/services/production-api.service';
import { ProductionOrder } from '../../core/models/production.model';
import { NotificationService } from '../../shared/services/notification.service';

@Component({
  selector: 'app-production-list',
  imports: [
    RouterLink,
    ReactiveFormsModule,
    MatTableModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule
  ],
  templateUrl: './production-list.component.html',
  styleUrl: './production-list.component.scss'
})
export class ProductionListComponent implements OnInit {
  private readonly api = inject(ProductionApiService);
  private readonly fb = inject(FormBuilder);
  private readonly notifications = inject(NotificationService);

  protected readonly orders = signal<ProductionOrder[]>([]);
  protected readonly columns = ['orderNumber', 'statusCode', 'plannedWindowCount', 'actualWindowCount', 'actions'];

  readonly createForm = this.fb.nonNullable.group({
    orderNumber: ['', [Validators.required, Validators.maxLength(32)]],
    description: [''],
    plannedWindowCount: [10, [Validators.required, Validators.min(1)]]
  });

  ngOnInit(): void {
    this.reload();
  }

  reload(): void {
    this.api.getOrders().subscribe((res) => this.orders.set(res.data));
  }

  create(): void {
    if (this.createForm.invalid) return;
    this.api.createOrder(this.createForm.getRawValue()).subscribe({
      next: () => {
        this.notifications.success('Orden creada.');
        this.createForm.reset({ orderNumber: '', description: '', plannedWindowCount: 10 });
        this.reload();
      }
    });
  }
}
