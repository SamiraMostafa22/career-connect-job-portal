import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';

import { ApplicationDetails, DashboardStats, JobDetails } from '../../models/app.models';
import { ApplicationService } from '../../services/application.service';
import { DashboardService } from '../../services/dashboard.service';
import { JobService } from '../../services/job.service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-dashboard.component.html'
})
export class AdminDashboardComponent implements OnInit {
  stats: DashboardStats = {};
  jobs: JobDetails[] = [];
  applications: ApplicationDetails[] = [];

  constructor(
    private dashboardService: DashboardService,
    private jobService: JobService,
    private applicationService: ApplicationService
  ) {
  }

  ngOnInit(): void {
    this.dashboardService.getStats().subscribe({
      next: (result) => this.stats = result
    });

    this.jobService.getJobs().subscribe({
      next: (result) => this.jobs = result
    });

    this.applicationService.getAll().subscribe({
      next: (result) => this.applications = result
    });
  }
}
