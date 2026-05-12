import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';

import { API_BASE_URL } from './api.service';
import { AuthUser, LoginDto, RegisterApplicantDto, RegisterCompanyDto } from '../models/app.models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly storageKey = 'careerConnectUser';
  private readonly authUrl = `${API_BASE_URL}/auth`;

  constructor(private http: HttpClient, private router: Router) {
  }

  login(dto: LoginDto): Observable<AuthUser> {
    return this.http.post<AuthUser>(`${this.authUrl}/login`, dto)
      .pipe(tap(user => this.saveUser(user)));
  }

  registerApplicant(dto: RegisterApplicantDto): Observable<AuthUser> {
    return this.http.post<AuthUser>(`${this.authUrl}/register-applicant`, dto)
      .pipe(tap(user => this.saveUser(user)));
  }

  registerCompany(dto: RegisterCompanyDto): Observable<AuthUser> {
    return this.http.post<AuthUser>(`${this.authUrl}/register-company`, dto)
      .pipe(tap(user => this.saveUser(user)));
  }

  saveUser(user: AuthUser): void {
    localStorage.setItem(this.storageKey, JSON.stringify(user));
  }

  getCurrentUser(): AuthUser | null {
    const value = localStorage.getItem(this.storageKey);
    return value ? JSON.parse(value) as AuthUser : null;
  }

  isLoggedIn(): boolean {
    return !!this.getCurrentUser();
  }

  hasRole(role: string): boolean {
    return this.getCurrentUser()?.role === role;
  }

  logout(): void {
    localStorage.removeItem(this.storageKey);
    this.router.navigate(['/login']);
  }

  dashboardPath(): string {
    const role = this.getCurrentUser()?.role;

    if (role === 'Applicant') {
      return '/applicant-dashboard';
    }

    if (role === 'Company') {
      return '/company-dashboard';
    }

    if (role === 'Admin') {
      return '/admin-dashboard';
    }

    return '/jobs';
  }
}
