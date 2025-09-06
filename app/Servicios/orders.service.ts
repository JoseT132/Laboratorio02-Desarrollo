import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateOrderRequest, Order } from '../Modelos/models';

@Injectable({ providedIn: 'root' })
export class OrdersService {
  constructor(private http: HttpClient) {}

  create(payload: CreateOrderRequest): Observable<Order> {
    return this.http.post<Order>('/orders', payload);
  }
}
