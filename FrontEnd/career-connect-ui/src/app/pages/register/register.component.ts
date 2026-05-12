import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html'
})
export class RegisterComponent {
  accountType: 'Applicant' | 'Company' = 'Applicant';
  loading = false;
  error = '';

  form = this.fb.group({
    fullName: ['', [Validators.required, Validators.maxLength(150)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],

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
    private authService: AuthService,
    private router: Router
  ) {
  }

  setType(type: 'Applicant' | 'Company'): void {
    this.accountType = type;
    this.error = '';
  }

  submit(): void {
    this.error = '';

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    if (this.accountType === 'Company' && !this.form.value.companyName) {
      this.error = 'Company name is required.';
      return;
    }

    this.loading = true;

    if (this.accountType === 'Applicant') {
      this.authService.registerApplicant({
        fullName: this.form.value.fullName || '',
        email: this.form.value.email || '',
        password: this.form.value.password || '',
        phone: this.form.value.phone || '',
        location: this.form.value.location || '',
        resumeUrl: this.form.value.resumeUrl || '',
        bio: this.form.value.bio || '',
        yearsOfExperience: Number(this.form.value.yearsOfExperience || 0),
        expectedSalary: this.form.value.expectedSalary ? Number(this.form.value.expectedSalary) : null
      }).subscribe({
        next: () => this.router.navigate(['/applicant-dashboard']),
        error: (err) => {
          this.error = err.error?.message || 'Registration failed.';
          this.loading = false;
        }
      });

      return;
    }

    this.authService.registerCompany({
      fullName: this.form.value.fullName || '',
      email: this.form.value.email || '',
      password: this.form.value.password || '',
      companyName: this.form.value.companyName || '',
      industry: this.form.value.industry || '',
      location: this.form.value.location || '',
      website: this.form.value.website || '',
      logoUrl: this.form.value.logoUrl || '',
      description: this.form.value.description || ''
    }).subscribe({
      next: () => this.router.navigate(['/company-dashboard']),
      error: (err) => {
        this.error = err.error?.message || 'Registration failed.';
        this.loading = false;
      }
    });
  }
}
