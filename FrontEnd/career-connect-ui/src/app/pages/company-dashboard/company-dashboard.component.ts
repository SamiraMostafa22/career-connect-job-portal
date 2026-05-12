import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';

import { ApplicationDetails, DashboardStats, JobDetails } from '../../models/app.models';
import { ApplicationService } from '../../services/application.service';
import { AuthService } from '../../services/auth.service';
import { DashboardService } from '../../services/dashboard.service';
import { JobService } from '../../services/job.service';

@Component({
  selector: 'app-company-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './company-dashboard.component.html'
})
export class CompanyDashboardComponent implements OnInit {
  stats: DashboardStats = {};
  jobs: JobDetails[] = [];
  applications: ApplicationDetails[] = [];
  message = '';

  constructor(
    public auth: AuthService,
    private dashboardService: DashboardService,
    private jobService: JobService,
    private applicationService: ApplicationService
  ) {
  }

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    const companyId = this.auth.getCurrentUser()?.companyId;

    if (!companyId) {
      return;
    }

    this.dashboardService.getCompanyStats(companyId).subscribe({
      next: (result) => this.stats = result
    });

    this.jobService.getCompanyJobs(companyId).subscribe({
      next: (result) => this.jobs = result
    });

    this.applicationService.getByCompany(companyId).subscribe({
      next: (result) => this.applications = result
    });
  }

  updateJobStatus(job: JobDetails, status: string): void {
    this.jobService.updateStatus(job.jobId, status).subscribe({
      next: () => {
        this.message = 'Job status updated.';
        this.loadData();
      },
      error: () => this.message = 'Could not update job status.'
    });
  }

  updateApplicationStatus(applicationId: number, status: string): void {
    this.applicationService.updateStatus(applicationId, status).subscribe({
      next: () => {
        this.message = 'Application status updated.';
        this.loadData();
      },
      error: () => this.message = 'Could not update application status.'
    });
  }
}
