import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import {
  AdvanceStationRequest,
  DashboardSummary,
  ProductionOrder,
  Station,
  WindowItem,
  WindowMovement
} from '../models/production.model';

@Injectable({ providedIn: 'root' })
export class ProductionApiService {
  private readonly base = environment.apiUrl;

  constructor(private readonly http: HttpClient) {}

  getDashboard() {
    return this.http.get<ApiResponse<DashboardSummary>>(`${this.base}/dashboard/summary`);
  }

  getOrders(status?: string) {
    return this.http.get<ApiResponse<ProductionOrder[]>>(
      `${this.base}/production-orders`,
      { params: status ? { status } : {} }
    );
  }

  getOrder(id: number) {
    return this.http.get<ApiResponse<ProductionOrder>>(`${this.base}/production-orders/${id}`);
  }

  createOrder(payload: { orderNumber: string; description?: string; plannedWindowCount: number }) {
    return this.http.post<ApiResponse<ProductionOrder>>(`${this.base}/production-orders`, payload);
  }

  createWindows(orderId: number, count: number) {
    return this.http.post<ApiResponse<WindowItem[]>>(
      `${this.base}/production-orders/${orderId}/windows`,
      { count }
    );
  }

  getWindows(orderId: number) {
    return this.http.get<ApiResponse<WindowItem[]>>(
      `${this.base}/production-orders/${orderId}/windows`
    );
  }

  getWindow(publicId: string) {
    return this.http.get<ApiResponse<WindowItem>>(`${this.base}/windows/${publicId}`);
  }

  advanceWindow(publicId: string, payload: AdvanceStationRequest) {
    return this.http.post<ApiResponse<WindowItem>>(
      `${this.base}/windows/${publicId}/advance`,
      payload
    );
  }

  getTraceability(publicId: string) {
    return this.http.get<ApiResponse<WindowMovement[]>>(
      `${this.base}/windows/${publicId}/traceability`
    );
  }

  getQrUrl(publicId: string) {
    return `${this.base}/windows/${publicId}/qr`;
  }

  getStations() {
    return this.http.get<ApiResponse<Station[]>>(`${this.base}/stations`);
  }
}
