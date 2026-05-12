import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { AuthService } from '../../services/auth.service';
import { ProfileService } from '../../services/profile.service';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './profile.component.html'
})
export class ProfileComponent implements OnInit {
  message = '';
  error = '';
  role = '';

  form = this.fb.group({
    id: [0],
    userId: [0],
    fullName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],

    phone: [''],
    location: [''],
    resumeUrl: [''],
    bio: [''],
    yearsOfExperience: [0],
    expectedSalary: [null],

    companyName: [''],
    industry: [''],
    website: [''],
    logoUrl: [''],
    description: ['']
  });

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private profileService: ProfileService
  ) {
  }

  ngOnInit(): void {
    const user = this.auth.getCurrentUser();
    this.role = user?.role || '';

    if (user?.role === 'Applicant' && user.applicantId) {
      this.profileService.getApplicant(user.applicantId).subscribe({
        next: (profile) => this.form.patchValue(profile as any)
      });
    }

    if (user?.role === 'Company' && user.companyId) {
      this.profileService.getCompany(user.companyId).subscribe({
        next: (profile) => this.form.patchValue(profile as any)
      });
    }

    if (user?.role === 'Admin') {
      this.form.patchValue({
        fullName: user.fullName,
        email: user.email
      });
    }
  }

  save(): void {
    this.message = '';
    this.error = '';

    if (this.role === 'Applicant') {
      const id = Number(this.form.value.id || 0);

      this.profileService.updateApplicant(id, this.form.value as any).subscribe({
        next: () => this.message = 'Profile updated successfully.',
        error: (err) => this.error = err.error?.message || 'Could not update profile.'
      });
    }

    if (this.role === 'Company') {
      const id = Number(this.form.value.id || 0);

      this.profileService.updateCompany(id, this.form.value as any).subscribe({
        next: () => this.message = 'Profile updated successfully.',
        error: (err) => this.error = err.error?.message || 'Could not update profile.'
      });
    }
  }
}
