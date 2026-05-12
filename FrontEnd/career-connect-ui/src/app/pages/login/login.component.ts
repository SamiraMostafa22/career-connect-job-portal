import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';

import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html'
})
export class LoginComponent {
  loading = false;
  error = '';

  form = this.fb.group({
    email: ['mariam.applicant@example.com', [Validators.required, Validators.email]],
    password: ['Applicant@123', [Validators.required, Validators.minLength(6)]]
  });

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private route: ActivatedRoute
  ) {
  }

  quickLogin(type: 'Applicant' | 'Company' | 'Admin'): void {
    if (type === 'Applicant') {
      this.form.patchValue({ email: 'mariam.applicant@example.com', password: 'Applicant@123' });
    }

    if (type === 'Company') {
      this.form.patchValue({ email: 'hr@technova.com', password: 'Company@123' });
    }

    if (type === 'Admin') {
      this.form.patchValue({ email: 'admin@careerconnect.com', password: 'Admin@123' });
    }
  }

  submit(): void {
    this.error = '';

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading = true;

    this.authService.login({
      email: this.form.value.email || '',
      password: this.form.value.password || ''
    }).subscribe({
      next: () => {
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
        this.router.navigateByUrl(returnUrl || this.authService.dashboardPath());
      },
      error: (err) => {
        this.error = err.error?.message || 'Login failed.';
        this.loading = false;
      }
    });
  }
}
