export interface AuthUser {
  userId: number;
  applicantId?: number | null;
  companyId?: number | null;
  fullName: string;
  email: string;
  role: 'Applicant' | 'Company' | 'Admin';
  message: string;
}

export interface LoginDto {
  email: string;
  password: string;
}

export interface RegisterApplicantDto {
  fullName: string;
  email: string;
  password: string;
  phone?: string;
  location?: string;
  resumeUrl?: string;
  bio?: string;
  yearsOfExperience: number;
  expectedSalary?: number | null;
}

export interface RegisterCompanyDto {
  fullName: string;
  email: string;
  password: string;
  companyName: string;
  industry?: string;
  location?: string;
  website?: string;
  logoUrl?: string;
  description?: string;
}

export interface JobDetails {
  jobId: number;
  title: string;
  description: string;
  responsibilities?: string;
  qualifications?: string;
  benefits?: string;
  location: string;
  jobType: string;
  workMode: string;
  minSalary?: number | null;
  maxSalary?: number | null;
  status: string;
  postedAt: string;
  deadline?: string | null;
  companyId: number;
  companyName: string;
  industry?: string;
  logoUrl?: string;
  website?: string;
}

export interface CreateJobDto {
  companyId: number;
  title: string;
  description: string;
  responsibilities?: string;
  qualifications?: string;
  benefits?: string;
  location: string;
  jobType: string;
  workMode: string;
  minSalary?: number | null;
  maxSalary?: number | null;
  status: string;
  deadline?: string | null;
}

export interface ApplicationDetails {
  applicationId: number;
  applicationStatus: string;
  coverLetter?: string;
  resumeUrl?: string;
  appliedAt: string;
  applicantId: number;
  applicantName: string;
  applicantEmail: string;
  phone?: string;
  applicantLocation?: string;
  yearsOfExperience: number;
  jobId: number;
  jobTitle: string;
  jobType: string;
  workMode: string;
  companyId: number;
  companyName: string;
}

export interface CreateApplicationDto {
  jobId: number;
  applicantId: number;
  coverLetter?: string;
  resumeUrl?: string;
}

export interface CreateSavedJobDto {
  applicantId: number;
  jobId: number;
}

export interface DashboardStats {
  users?: number;
  applicants?: number;
  companies?: number;
  jobs?: number;
  openJobs?: number;
  applications?: number;
  savedJobs?: number;
  notifications?: number;
  pausedJobs?: number;
  closedJobs?: number;
  shortlisted?: number;
  reviewed?: number;
  accepted?: number;
}

export interface ApplicantProfile {
  id: number;
  userId: number;
  fullName: string;
  email: string;
  phone?: string;
  location?: string;
  resumeUrl?: string;
  bio?: string;
  yearsOfExperience: number;
  expectedSalary?: number | null;
}

export interface CompanyProfile {
  id: number;
  userId: number;
  fullName: string;
  email: string;
  companyName: string;
  industry?: string;
  location?: string;
  website?: string;
  logoUrl?: string;
  description?: string;
}

export interface NotificationItem {
  id: number;
  userId: number;
  title: string;
  message: string;
  isRead: boolean;
  createdAt: string;
}
