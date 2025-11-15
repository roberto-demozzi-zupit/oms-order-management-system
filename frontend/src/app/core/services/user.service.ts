import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment.development';
import { User, CreateUserRequest, UpdateUserRoleRequest } from '../models/user.model';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private apiUrl = `${environment.apiUrl}/users`;

  constructor(private http: HttpClient) {}

  getAllUsers(): Observable<User[]> {
    return this.http.get<User[]>(this.apiUrl);
  }

  getUserById(id: string): Observable<User> {
    return this.http.get<User>(`${this.apiUrl}/${id}`);
  }

  createUser(request: CreateUserRequest): Observable<User> {
    return this.http.post<User>(this.apiUrl, request);
  }

  updateUserEnabledStatus(id: string, enabled: boolean): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}/enabled`, enabled);
  }

  assignRoleToUser(id: string, request: UpdateUserRoleRequest): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}/role`, request);
  }

  getUserRoles(id: string): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/${id}/roles`);
  }

  enableUser(userId: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${userId}/enable`, {});
  }

  disableUser(userId: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${userId}/disable`, {});
  }

  toggleUserStatus(userId: string, action: 'enable' | 'disable'): Observable<void> {
    return action === 'enable' ? this.enableUser(userId) : this.disableUser(userId);
  }
}
