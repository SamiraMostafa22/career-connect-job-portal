import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { API_BASE_URL } from './api.service';
import { ApplicantProfile, CompanyProfile } from '../models/app.models';

@Injectable({
  providedIn: 'root'
})
export class ProfileService {
  constructor(private http: HttpClient) {
  }

  getApplicant(id: number): Observable<ApplicantProfile> {
    return this.http.get<ApplicantProfile>(`${API_BASE_URL}/applicants/${id}`);
  }

  updateApplicant(id: number, dto: ApplicantProfile): Observable<void> {
    return this.http.put<void>(`${API_BASE_URL}/applicants/${id}`, dto);
  }

  getCompany(id: number): Observable<CompanyProfile> {
    return this.http.get<CompanyProfile>(`${API_BASE_URL}/companies/${id}`);
  }

  updateCompany(id: number, dto: CompanyProfile): Observable<void> {
    return this.http.put<void>(`${API_BASE_URL}/companies/${id}`, dto);
  }
}
