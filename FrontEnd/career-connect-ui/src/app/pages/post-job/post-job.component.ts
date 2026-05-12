import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';

import { AuthService } from '../../services/auth.service';
import { JobService } from '../../services/job.service';

@Component({
  selector: 'app-post-job',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './post-job.component.html'
})
export class PostJobComponent {
  loading = false;
  error = '';

  form = this.fb.group({
    title: ['', Validators.required],
    description: ['', Validators.required],
    responsibilities: [''],
    qualifications: [''],
    benefits: [''],
    location: ['', Validators.required],
    jobType: ['Full Time', Validators.required],
    workMode: ['Hybrid', Validators.required],
    minSalary: [null],
    maxSalary: [null],
    status: ['Open', Validators.required],
    deadline: ['']
  });

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private jobService: JobService,
    private router: Router
  ) {
  }

  submit(): void {
    this.error = '';

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const companyId = this.auth.getCurrentUser()?.companyId;

    if (!companyId) {
      this.error = 'Company login is required.';
      return;
    }

    this.loading = true;

    this.jobService.createJob({
      companyId,
      title: this.form.value.title || '',
      description: this.form.value.description || '',
      responsibilities: this.form.value.responsibilities || '',
      qualifications: this.form.value.qualifications || '',
      benefits: this.form.value.benefits || '',
      location: this.form.value.location || '',
      jobType: this.form.value.jobType || 'Full Time',
      workMode: this.form.value.workMode || 'Hybrid',
      minSalary: this.form.value.minSalary ? Number(this.form.value.minSalary) : null,
      maxSalary: this.form.value.maxSalary ? Number(this.form.value.maxSalary) : null,
      status: this.form.value.status || 'Open',
      deadline: this.form.value.deadline || null
    }).subscribe({
      next: () => this.router.navigate(['/company-dashboard']),
      error: (err) => {
        this.error = err.error?.message || 'Could not create job.';
        this.loading = false;
      }
    });
  }
}
