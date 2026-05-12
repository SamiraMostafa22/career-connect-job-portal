import { Routes } from '@angular/router';

import { adminGuard } from './guards/admin.guard';
import { applicantGuard } from './guards/applicant.guard';
import { authGuard } from './guards/auth.guard';
import { companyGuard } from './guards/company.guard';

import { AdminDashboardComponent } from './pages/admin-dashboard/admin-dashboard.component';
import { ApplicantDashboardComponent } from './pages/applicant-dashboard/applicant-dashboard.component';
import { ApplicationsComponent } from './pages/applications/applications.component';
import { CompanyDashboardComponent } from './pages/company-dashboard/company-dashboard.component';
import { HomeComponent } from './pages/home/home.component';
import { JobDetailsComponent } from './pages/job-details/job-details.component';
import { JobsComponent } from './pages/jobs/jobs.component';
import { LoginComponent } from './pages/login/login.component';
import { NotFoundComponent } from './pages/not-found/not-found.component';
import { NotificationsComponent } from './pages/notifications/notifications.component';
import { PostJobComponent } from './pages/post-job/post-job.component';
import { ProfileComponent } from './pages/profile/profile.component';
import { RegisterComponent } from './pages/register/register.component';
import { SavedJobsComponent } from './pages/saved-jobs/saved-jobs.component';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'jobs', component: JobsComponent },
  { path: 'jobs/:id', component: JobDetailsComponent },

  { path: 'applicant-dashboard', component: ApplicantDashboardComponent, canActivate: [applicantGuard] },
  { path: 'company-dashboard', component: CompanyDashboardComponent, canActivate: [companyGuard] },
  { path: 'admin-dashboard', component: AdminDashboardComponent, canActivate: [adminGuard] },

  { path: 'post-job', component: PostJobComponent, canActivate: [companyGuard] },
  { path: 'saved-jobs', component: SavedJobsComponent, canActivate: [applicantGuard] },
  { path: 'applications', component: ApplicationsComponent, canActivate: [authGuard] },
  { path: 'profile', component: ProfileComponent, canActivate: [authGuard] },
  { path: 'notifications', component: NotificationsComponent, canActivate: [authGuard] },

  { path: '**', component: NotFoundComponent }
];
