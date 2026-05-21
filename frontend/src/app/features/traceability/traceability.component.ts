import { Component, inject, signal } from '@angular/core';

import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { MatCardModule } from '@angular/material/card';

import { MatFormFieldModule } from '@angular/material/form-field';

import { MatInputModule } from '@angular/material/input';

import { MatButtonModule } from '@angular/material/button';

import { MatSelectModule } from '@angular/material/select';

import { MatTableModule } from '@angular/material/table';

import { DatePipe } from '@angular/common';

import { ProductionApiService } from '../../core/services/production-api.service';

import { Station, WindowItem, WindowMovement } from '../../core/models/production.model';

import { NotificationService } from '../../shared/services/notification.service';

import { getMovementActionLabel, getMovementRouteLabel } from '../../shared/utils/movement-label.util';



@Component({

  selector: 'app-traceability',

  imports: [

    ReactiveFormsModule,

    MatCardModule,

    MatFormFieldModule,

    MatInputModule,

    MatButtonModule,

    MatSelectModule,

    MatTableModule,

    DatePipe

  ],

  templateUrl: './traceability.component.html',

  styleUrl: './traceability.component.scss'

})

export class TraceabilityComponent {

  private readonly api = inject(ProductionApiService);

  private readonly fb = inject(FormBuilder);

  private readonly notifications = inject(NotificationService);



  protected readonly window = signal<WindowItem | null>(null);

  protected readonly movements = signal<WindowMovement[]>([]);

  protected readonly stations = signal<Station[]>([]);

  protected readonly historyColumns = [

    'performedAtUtc',

    'actionCode',

    'route',

    'performedByDisplayName'

  ];



  protected readonly getMovementActionLabel = getMovementActionLabel;

  protected readonly getMovementRouteLabel = getMovementRouteLabel;



  readonly searchForm = this.fb.nonNullable.group({

    publicId: ['', Validators.required]

  });



  readonly advanceForm = this.fb.nonNullable.group({

    stationCode: ['Corte', Validators.required],

    actionCode: ['StationStarted' as const, Validators.required],

    notes: ['']

  });



  constructor() {

    this.api.getStations().subscribe((res) => this.stations.set(res.data));

  }



  search(): void {

    const id = this.searchForm.value.publicId?.trim();

    if (!id) return;

    this.api.getWindow(id).subscribe({

      next: (res) => {

        this.window.set(res.data);

        this.loadHistory(id);

      }

    });

  }



  private loadHistory(publicId: string): void {

    this.api.getTraceability(publicId).subscribe((res) => this.movements.set(res.data));

  }



  advance(): void {

    const w = this.window();

    if (!w || this.advanceForm.invalid) return;

    this.api.advanceWindow(w.publicId, this.advanceForm.getRawValue()).subscribe({

      next: (res) => {

        this.window.set(res.data);

        this.notifications.success('Movimiento registrado.');

        this.loadHistory(w.publicId);

      }

    });

  }

}


