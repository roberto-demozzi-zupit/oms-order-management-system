import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment.development';
import { 
  Order, 
  CreateOrderRequest, 
  UpdateOrderRequest, 
  AssignOrderRequest,
  UpdateOrderStatusRequest,
  Comment,
  CreateCommentRequest 
} from '../models/order.model';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private apiUrl = `${environment.apiUrl}/orders`;

  constructor(private http: HttpClient) {}

  getAllOrders(): Observable<Order[]> {
    return this.http.get<Order[]>(this.apiUrl);
  }

  getOrderById(id: string): Observable<Order> {
    return this.http.get<Order>(`${this.apiUrl}/${id}`);
  }

  createOrder(request: CreateOrderRequest): Observable<Order> {
    return this.http.post<Order>(this.apiUrl, request);
  }

  updateOrder(id: string, request: UpdateOrderRequest): Observable<Order> {
    return this.http.put<Order>(`${this.apiUrl}/${id}`, request);
  }

  deleteOrder(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  assignOrder(id: string, request: AssignOrderRequest): Observable<Order> {
    return this.http.put<Order>(`${this.apiUrl}/${id}/assign`, request);
  }

  updateOrderStatus(id: string, request: UpdateOrderStatusRequest): Observable<Order> {
    return this.http.put<Order>(`${this.apiUrl}/${id}/status`, request);
  }

  getCommentsByOrderId(orderId: string): Observable<Comment[]> {
    return this.http.get<Comment[]>(`${environment.apiUrl}/comments/order/${orderId}`);
  }

  getComments(orderId: string): Observable<Comment[]> {
    return this.getCommentsByOrderId(orderId);
  }

  addComment(orderId: string, request: CreateCommentRequest): Observable<Comment> {
    return this.http.post<Comment>(`${environment.apiUrl}/comments`, { ...request, orderId });
  }
}
