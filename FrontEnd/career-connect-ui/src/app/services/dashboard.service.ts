import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { API_BASE_URL } from './api.service';
import { DashboardStats } from '../models/app.models';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  private readonly url = `${API_BASE_URL}/dashboard`;

  constructor(private http: HttpClient) {
  }

  getStats(): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(`${this.url}/stats`);
  }

  getCompanyStats(companyId: number): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(`${this.url}/company/${companyId}`);
  }

  getApplicantStats(applicantId: number): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(`${this.url}/applicant/${applicantId}`);
  }
}
