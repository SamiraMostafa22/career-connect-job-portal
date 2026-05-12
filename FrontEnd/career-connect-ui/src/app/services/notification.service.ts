import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { API_BASE_URL } from './api.service';
import { NotificationItem } from '../models/app.models';

@Injectable({
  providedIn: 'root'
})
export class NotificationService {
  private readonly url = `${API_BASE_URL}/notifications`;

  constructor(private http: HttpClient) {
  }

  getByUser(userId: number): Observable<NotificationItem[]> {
    return this.http.get<NotificationItem[]>(`${this.url}/user/${userId}`);
  }

  markAsRead(id: number): Observable<void> {
    return this.http.patch<void>(`${this.url}/${id}/read`, {});
  }

  deleteNotification(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
