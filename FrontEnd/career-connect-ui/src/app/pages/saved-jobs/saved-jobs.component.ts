import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';

import { JobDetails } from '../../models/app.models';
import { AuthService } from '../../services/auth.service';
import { SavedJobService } from '../../services/saved-job.service';

@Component({
  selector: 'app-saved-jobs',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './saved-jobs.component.html'
})
export class SavedJobsComponent implements OnInit {
  jobs: JobDetails[] = [];
  message = '';

  constructor(
    private auth: AuthService,
    private savedJobService: SavedJobService
  ) {
  }

  ngOnInit(): void {
    this.loadSavedJobs();
  }

  loadSavedJobs(): void {
    const applicantId = this.auth.getCurrentUser()?.applicantId;

    if (!applicantId) {
      return;
    }

    this.savedJobService.getSavedJobs(applicantId).subscribe({
      next: (result) => this.jobs = result
    });
  }

  remove(job: JobDetails): void {
    const applicantId = this.auth.getCurrentUser()?.applicantId;

    if (!applicantId) {
      return;
    }

    this.savedJobService.removeSavedJob(applicantId, job.jobId).subscribe({
      next: () => {
        this.message = 'Saved job removed.';
        this.loadSavedJobs();
      }
    });
  }
}
