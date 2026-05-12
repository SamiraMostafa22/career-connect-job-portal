import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { JobDetails } from '../../models/app.models';
import { AuthService } from '../../services/auth.service';
import { JobService } from '../../services/job.service';
import { SavedJobService } from '../../services/saved-job.service';

@Component({
  selector: 'app-jobs',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './jobs.component.html',
  styleUrl: './jobs.component.css'
})
export class JobsComponent implements OnInit {
  jobs: JobDetails[] = [];
  loading = false;
  message = '';

  filterForm = this.fb.group({
    keyword: [''],
    location: [''],
    jobType: [''],
    workMode: [''],
    status: ['Open']
  });

  constructor(
    public auth: AuthService,
    private fb: FormBuilder,
    private jobService: JobService,
    private savedJobService: SavedJobService
  ) {
  }

  ngOnInit(): void {
    this.loadJobs();
  }

  loadJobs(): void {
    this.loading = true;
    this.message = '';

    this.jobService.getJobs(this.filterForm.value).subscribe({
      next: (result) => {
        this.jobs = result;
        this.loading = false;
      },
      error: () => {
        this.message = 'Could not load jobs. Make sure backend is running.';
        this.loading = false;
      }
    });
  }

  resetFilters(): void {
    this.filterForm.reset({
      keyword: '',
      location: '',
      jobType: '',
      workMode: '',
      status: 'Open'
    });

    this.loadJobs();
  }

  saveJob(job: JobDetails): void {
    const applicantId = this.auth.getCurrentUser()?.applicantId;

    if (!applicantId) {
      this.message = 'Please login as applicant to save jobs.';
      return;
    }

    this.savedJobService.saveJob({
      applicantId,
      jobId: job.jobId
    }).subscribe({
      next: () => this.message = 'Job saved successfully.',
      error: (err) => this.message = err.error?.message || 'Could not save this job.'
    });
  }
}
