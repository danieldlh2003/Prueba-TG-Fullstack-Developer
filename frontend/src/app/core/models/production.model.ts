export interface ProductionOrder {
  id: number;
  orderNumber: string;
  description?: string;
  plannedWindowCount: number;
  statusCode: string;
  createdAtUtc: string;
  startedAtUtc?: string;
  completedAtUtc?: string;
  actualWindowCount: number;
  completedWindowCount: number;
}

export interface WindowItem {
  id: number;
  publicId: string;
  productionOrderId: number;
  orderNumber?: string;
  windowSequence: number;
  qrPayload: string;
  currentStationCode?: string;
  currentStationName?: string;
  statusCode: string;
  createdAtUtc: string;
  completedAtUtc?: string;
}

export interface WindowMovement {
  id: number;
  actionCode: string;
  fromStationCode?: string;
  toStationCode?: string;
  notes?: string;
  performedByDisplayName: string;
  performedAtUtc: string;
}

export interface Station {
  id: number;
  code: string;
  name: string;
  sequenceOrder: number;
}

export interface OrderProgress {
  orderId: number;
  orderNumber: string;
  statusCode: string;
  plannedWindowCount: number;
  actualWindowCount: number;
  completedWindowCount: number;
  progressPercent: number;
}

export interface DashboardSummary {
  stations: StationSummary[];
  activeOrders: number;
  pendingWindows: number;
  completedToday: number;
  orderProgress: OrderProgress[];
}

export interface StationSummary {
  stationId: number;
  stationCode: string;
  stationName: string;
  sequenceOrder: number;
  windowsInStation: number;
}

export interface AdvanceStationRequest {
  stationCode: string;
  actionCode: 'StationStarted' | 'StationCompleted';
  notes?: string;
}
