import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { API_BASE_URL } from './api.service';
import { CreateSavedJobDto, JobDetails } from '../models/app.models';

@Injectable({
  providedIn: 'root'
})
export class SavedJobService {
  private readonly url = `${API_BASE_URL}/savedjobs`;

  constructor(private http: HttpClient) {
  }

  getSavedJobs(applicantId: number): Observable<JobDetails[]> {
    return this.http.get<JobDetails[]>(`${this.url}/applicant/${applicantId}`);
  }

  saveJob(dto: CreateSavedJobDto): Observable<unknown> {
    return this.http.post(this.url, dto);
  }

  removeSavedJob(applicantId: number, jobId: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/applicant/${applicantId}/job/${jobId}`);
  }
}
