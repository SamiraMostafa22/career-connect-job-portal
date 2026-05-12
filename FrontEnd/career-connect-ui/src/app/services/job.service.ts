import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { API_BASE_URL } from './api.service';
import { CreateJobDto, JobDetails } from '../models/app.models';

@Injectable({
  providedIn: 'root'
})
export class JobService {
  private readonly url = `${API_BASE_URL}/jobs`;

  constructor(private http: HttpClient) {
  }

  getJobs(filters?: {
    keyword?: string;
    location?: string;
    jobType?: string;
    workMode?: string;
    status?: string;
  }): Observable<JobDetails[]> {
    let params = new HttpParams();

    if (filters) {
      Object.entries(filters).forEach(([key, value]) => {
        if (value) {
          params = params.set(key, value);
        }
      });
    }

    return this.http.get<JobDetails[]>(this.url, { params });
  }

  getJob(id: number): Observable<JobDetails> {
    return this.http.get<JobDetails>(`${this.url}/${id}`);
  }

  getCompanyJobs(companyId: number): Observable<JobDetails[]> {
    return this.http.get<JobDetails[]>(`${this.url}/company/${companyId}`);
  }

  createJob(dto: CreateJobDto): Observable<CreateJobDto> {
    return this.http.post<CreateJobDto>(this.url, dto);
  }

  updateJob(id: number, dto: CreateJobDto): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}`, dto);
  }

  updateStatus(id: number, status: string): Observable<void> {
    return this.http.patch<void>(`${this.url}/${id}/status?status=${encodeURIComponent(status)}`, {});
  }

  deleteJob(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
