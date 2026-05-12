import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';

import { ApplicationDetails } from '../../models/app.models';
import { ApplicationService } from '../../services/application.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-applications',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './applications.component.html'
})
export class ApplicationsComponent implements OnInit {
  applications: ApplicationDetails[] = [];
  message = '';

  constructor(
    public auth: AuthService,
    private applicationService: ApplicationService
  ) {
  }

  ngOnInit(): void {
    this.loadApplications();
  }

  loadApplications(): void {
    const user = this.auth.getCurrentUser();

    if (!user) {
      return;
    }

    if (user.role === 'Applicant' && user.applicantId) {
      this.applicationService.getByApplicant(user.applicantId).subscribe({
        next: (result) => this.applications = result
      });
      return;
    }

    if (user.role === 'Company' && user.companyId) {
      this.applicationService.getByCompany(user.companyId).subscribe({
        next: (result) => this.applications = result
      });
      return;
    }

    this.applicationService.getAll().subscribe({
      next: (result) => this.applications = result
    });
  }

  updateStatus(applicationId: number, status: string): void {
    this.applicationService.updateStatus(applicationId, status).subscribe({
      next: () => {
        this.message = 'Application status updated.';
        this.loadApplications();
      },
      error: () => this.message = 'Could not update status.'
    });
  }

  deleteApplication(applicationId: number): void {
    this.applicationService.deleteApplication(applicationId).subscribe({
      next: () => {
        this.message = 'Application deleted.';
        this.loadApplications();
      }
    });
  }
}
