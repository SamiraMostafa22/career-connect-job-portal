# CareerConnect API

ASP.NET Core Web API for a Job Portal System.

## Database

Run `CareerConnectDB_FIXED.sql` in SQL Server Management Studio first.

## Run Backend

```bash
dotnet restore
dotnet run
```

Swagger:

```text
http://localhost:5160/swagger
```

## Main Endpoints

- POST /api/auth/login
- POST /api/auth/register-applicant
- POST /api/auth/register-company
- GET /api/jobs
- GET /api/jobs/{id}
- GET /api/jobs/company/{companyId}
- POST /api/jobs
- PUT /api/jobs/{id}
- PATCH /api/jobs/{id}/status
- GET /api/applications
- GET /api/applications/applicant/{applicantId}
- GET /api/applications/company/{companyId}
- POST /api/applications
- PATCH /api/applications/{id}/status
- GET /api/savedjobs/applicant/{applicantId}
- POST /api/savedjobs
- DELETE /api/savedjobs/applicant/{applicantId}/job/{jobId}
- GET /api/dashboard/stats
