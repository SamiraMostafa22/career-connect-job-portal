import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { API_BASE_URL } from './api.service';
import { ApplicationDetails, CreateApplicationDto } from '../models/app.models';

@Injectable({
  providedIn: 'root'
})
export class ApplicationService {
  private readonly url = `${API_BASE_URL}/applications`;

  constructor(private http: HttpClient) {
  }

  getAll(): Observable<ApplicationDetails[]> {
    return this.http.get<ApplicationDetails[]>(this.url);
  }

  getByApplicant(applicantId: number): Observable<ApplicationDetails[]> {
    return this.http.get<ApplicationDetails[]>(`${this.url}/applicant/${applicantId}`);
  }

  getByCompany(companyId: number): Observable<ApplicationDetails[]> {
    return this.http.get<ApplicationDetails[]>(`${this.url}/company/${companyId}`);
  }

  apply(dto: CreateApplicationDto): Observable<unknown> {
    return this.http.post(this.url, dto);
  }

  updateStatus(applicationId: number, status: string): Observable<void> {
    return this.http.patch<void>(`${this.url}/${applicationId}/status`, { status });
  }

  deleteApplication(applicationId: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${applicationId}`);
  }
}
