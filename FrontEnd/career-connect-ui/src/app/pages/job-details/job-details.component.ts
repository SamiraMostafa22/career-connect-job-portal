import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { JobDetails } from '../../models/app.models';
import { ApplicationService } from '../../services/application.service';
import { AuthService } from '../../services/auth.service';
import { JobService } from '../../services/job.service';
import { SavedJobService } from '../../services/saved-job.service';

@Component({
  selector: 'app-job-details',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './job-details.component.html'
})
export class JobDetailsComponent implements OnInit {
  job?: JobDetails;
  message = '';
  error = '';

  applyForm = this.fb.group({
    coverLetter: [''],
    resumeUrl: ['']
  });

  constructor(
    public auth: AuthService,
    private route: ActivatedRoute,
    private fb: FormBuilder,
    private jobService: JobService,
    private applicationService: ApplicationService,
    private savedJobService: SavedJobService
  ) {
  }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    this.jobService.getJob(id).subscribe({
      next: (result) => this.job = result,
      error: () => this.error = 'Job not found.'
    });
  }

  apply(): void {
    if (!this.job) {
      return;
    }

    const applicantId = this.auth.getCurrentUser()?.applicantId;

    if (!applicantId) {
      this.error = 'Please login as applicant first.';
      return;
    }

    this.applicationService.apply({
      jobId: this.job.jobId,
      applicantId,
      coverLetter: this.applyForm.value.coverLetter || '',
      resumeUrl: this.applyForm.value.resumeUrl || ''
    }).subscribe({
      next: () => {
        this.message = 'Application submitted successfully.';
        this.error = '';
      },
      error: (err) => {
        this.error = err.error?.message || 'Could not apply for this job.';
        this.message = '';
      }
    });
  }

  saveJob(): void {
    if (!this.job) {
      return;
    }

    const applicantId = this.auth.getCurrentUser()?.applicantId;

    if (!applicantId) {
      this.error = 'Please login as applicant first.';
      return;
    }

    this.savedJobService.saveJob({
      applicantId,
      jobId: this.job.jobId
    }).subscribe({
      next: () => {
        this.message = 'Job saved successfully.';
        this.error = '';
      },
      error: (err) => {
        this.error = err.error?.message || 'Could not save this job.';
        this.message = '';
      }
    });
  }
}
