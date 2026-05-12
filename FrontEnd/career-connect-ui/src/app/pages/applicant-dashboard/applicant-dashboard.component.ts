import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';

import { ApplicationDetails, DashboardStats } from '../../models/app.models';
import { ApplicationService } from '../../services/application.service';
import { AuthService } from '../../services/auth.service';
import { DashboardService } from '../../services/dashboard.service';

@Component({
  selector: 'app-applicant-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './applicant-dashboard.component.html'
})
export class ApplicantDashboardComponent implements OnInit {
  stats: DashboardStats = {};
  applications: ApplicationDetails[] = [];

  constructor(
    public auth: AuthService,
    private dashboardService: DashboardService,
    private applicationService: ApplicationService
  ) {
  }

  ngOnInit(): void {
    const applicantId = this.auth.getCurrentUser()?.applicantId;

    if (!applicantId) {
      return;
    }

    this.dashboardService.getApplicantStats(applicantId).subscribe({
      next: (result) => this.stats = result
    });

    this.applicationService.getByApplicant(applicantId).subscribe({
      next: (result) => this.applications = result
    });
  }
}
