USE master;
GO

IF DB_ID('CareerConnectDB') IS NOT NULL
BEGIN
    ALTER DATABASE CareerConnectDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CareerConnectDB;
END
GO

CREATE DATABASE CareerConnectDB;
GO

USE CareerConnectDB;
GO

CREATE TABLE Users
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(30) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

    CONSTRAINT CK_Users_Role
    CHECK (Role IN ('Applicant', 'Company', 'Admin'))
);
GO

CREATE TABLE Applicants
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    Phone NVARCHAR(30) NULL,
    Location NVARCHAR(150) NULL,
    ResumeUrl NVARCHAR(500) NULL,
    Bio NVARCHAR(1000) NULL,
    YearsOfExperience INT NOT NULL DEFAULT 0,
    ExpectedSalary DECIMAL(12,2) NULL,

    CONSTRAINT FK_Applicants_Users
    FOREIGN KEY (UserId) REFERENCES Users(Id)
    ON DELETE CASCADE,

    CONSTRAINT CK_Applicants_Experience
    CHECK (YearsOfExperience >= 0),

    CONSTRAINT CK_Applicants_ExpectedSalary
    CHECK (ExpectedSalary IS NULL OR ExpectedSalary >= 0)
);
GO

CREATE TABLE Companies
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    CompanyName NVARCHAR(150) NOT NULL,
    Industry NVARCHAR(150) NULL,
    Location NVARCHAR(150) NULL,
    Website NVARCHAR(300) NULL,
    LogoUrl NVARCHAR(500) NULL,
    Description NVARCHAR(1000) NULL,

    CONSTRAINT FK_Companies_Users
    FOREIGN KEY (UserId) REFERENCES Users(Id)
    ON DELETE CASCADE
);
GO

CREATE TABLE Jobs
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CompanyId INT NOT NULL,
    Title NVARCHAR(150) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    Responsibilities NVARCHAR(MAX) NULL,
    Qualifications NVARCHAR(MAX) NULL,
    Benefits NVARCHAR(MAX) NULL,
    Location NVARCHAR(150) NOT NULL,
    JobType NVARCHAR(50) NOT NULL,
    WorkMode NVARCHAR(50) NOT NULL,
    MinSalary DECIMAL(12,2) NULL,
    MaxSalary DECIMAL(12,2) NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'Open',
    PostedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    Deadline DATETIME2 NULL,

    CONSTRAINT FK_Jobs_Companies
    FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
    ON DELETE CASCADE,

    CONSTRAINT CK_Jobs_JobType
    CHECK (JobType IN ('Full Time', 'Part Time', 'Internship', 'Freelance', 'Contract')),

    CONSTRAINT CK_Jobs_WorkMode
    CHECK (WorkMode IN ('Onsite', 'Remote', 'Hybrid')),

    CONSTRAINT CK_Jobs_Status
    CHECK (Status IN ('Open', 'Paused', 'Closed')),

    CONSTRAINT CK_Jobs_Salary
    CHECK (
        (MinSalary IS NULL OR MinSalary >= 0)
        AND
        (MaxSalary IS NULL OR MaxSalary >= 0)
        AND
        (MinSalary IS NULL OR MaxSalary IS NULL OR MaxSalary >= MinSalary)
    )
);
GO

CREATE TABLE JobApplications
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    JobId INT NOT NULL,
    ApplicantId INT NOT NULL,
    CoverLetter NVARCHAR(2000) NULL,
    ResumeUrl NVARCHAR(500) NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'Submitted',
    AppliedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_JobApplications_Jobs
    FOREIGN KEY (JobId) REFERENCES Jobs(Id)
    ON DELETE NO ACTION,

    CONSTRAINT FK_JobApplications_Applicants
    FOREIGN KEY (ApplicantId) REFERENCES Applicants(Id)
    ON DELETE CASCADE,

    CONSTRAINT UQ_Applicant_Job
    UNIQUE (ApplicantId, JobId),

    CONSTRAINT CK_Applications_Status
    CHECK (Status IN ('Submitted', 'Reviewed', 'Shortlisted', 'Rejected', 'Accepted'))
);
GO

CREATE TABLE SavedJobs
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ApplicantId INT NOT NULL,
    JobId INT NOT NULL,
    SavedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_SavedJobs_Applicants
    FOREIGN KEY (ApplicantId) REFERENCES Applicants(Id)
    ON DELETE CASCADE,

    CONSTRAINT FK_SavedJobs_Jobs
    FOREIGN KEY (JobId) REFERENCES Jobs(Id)
    ON DELETE NO ACTION,

    CONSTRAINT UQ_Saved_Applicant_Job
    UNIQUE (ApplicantId, JobId)
);
GO

CREATE TABLE Skills
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    SkillName NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE ApplicantSkills
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ApplicantId INT NOT NULL,
    SkillId INT NOT NULL,

    CONSTRAINT FK_ApplicantSkills_Applicants
    FOREIGN KEY (ApplicantId) REFERENCES Applicants(Id)
    ON DELETE CASCADE,

    CONSTRAINT FK_ApplicantSkills_Skills
    FOREIGN KEY (SkillId) REFERENCES Skills(Id)
    ON DELETE CASCADE,

    CONSTRAINT UQ_Applicant_Skill
    UNIQUE (ApplicantId, SkillId)
);
GO

CREATE TABLE Notifications
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Title NVARCHAR(150) NOT NULL,
    Message NVARCHAR(500) NOT NULL,
    IsRead BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Notifications_Users
    FOREIGN KEY (UserId) REFERENCES Users(Id)
    ON DELETE CASCADE
);
GO

INSERT INTO Users (FullName, Email, PasswordHash, Role)
VALUES
('System Admin', 'admin@careerconnect.com', 'Admin@123', 'Admin'),
('Mariam Adel', 'mariam.applicant@example.com', 'Applicant@123', 'Applicant'),
('Omar Hassan', 'omar.applicant@example.com', 'Applicant@123', 'Applicant'),
('TechNova HR', 'hr@technova.com', 'Company@123', 'Company'),
('CodeWave HR', 'hr@codewave.com', 'Company@123', 'Company');
GO

INSERT INTO Applicants (UserId, Phone, Location, ResumeUrl, Bio, YearsOfExperience, ExpectedSalary)
VALUES
(2, '01011111111', 'Cairo, Egypt', 'https://example.com/resumes/mariam.pdf', 'Junior frontend developer interested in Angular and UI development.', 1, 12000),
(3, '01022222222', 'Giza, Egypt', 'https://example.com/resumes/omar.pdf', 'Backend developer with .NET and SQL Server practice.', 2, 16000);
GO

INSERT INTO Companies (UserId, CompanyName, Industry, Location, Website, LogoUrl, Description)
VALUES
(4, 'TechNova Solutions', 'Software Development', 'Cairo, Egypt', 'https://technova.example.com', 'https://example.com/logos/technova.png', 'A software company building enterprise web applications.'),
(5, 'CodeWave Agency', 'Digital Solutions', 'Alexandria, Egypt', 'https://codewave.example.com', 'https://example.com/logos/codewave.png', 'A digital agency focused on modern websites and cloud solutions.');
GO

INSERT INTO Jobs
(CompanyId, Title, Description, Responsibilities, Qualifications, Benefits, Location, JobType, WorkMode, MinSalary, MaxSalary, Status, Deadline)
VALUES
(1, 'Junior Angular Developer',
 'We are looking for a junior Angular developer to join our frontend team.',
 'Build responsive components, connect with REST APIs, and improve UI quality.',
 'HTML, CSS, TypeScript, Angular basics, Git basics.',
 'Learning plan, mentorship, flexible work.',
 'Cairo, Egypt', 'Full Time', 'Hybrid', 10000, 18000, 'Open', DATEADD(day, 30, GETDATE())),

(1, '.NET Backend Developer Intern',
 'Internship opportunity for students who want to practice ASP.NET Core Web API.',
 'Create APIs, work with SQL Server, and write clean backend logic.',
 'C#, OOP, SQL basics, ASP.NET Core basics.',
 'Certificate, training, real tasks.',
 'Cairo, Egypt', 'Internship', 'Onsite', 3000, 6000, 'Open', DATEADD(day, 25, GETDATE())),

(2, 'UI/UX Designer',
 'We need a creative UI/UX designer for web and mobile projects.',
 'Create wireframes, prototypes, user flows, and modern designs.',
 'Figma, design principles, user research basics.',
 'Creative environment and portfolio projects.',
 'Alexandria, Egypt', 'Part Time', 'Remote', 8000, 14000, 'Open', DATEADD(day, 20, GETDATE()));
GO

INSERT INTO JobApplications (JobId, ApplicantId, CoverLetter, ResumeUrl, Status)
VALUES
(1, 1, 'I am interested in this Angular role and I have built Angular projects.', 'https://example.com/resumes/mariam.pdf', 'Submitted'),
(2, 2, 'I want to improve my ASP.NET Core skills through this internship.', 'https://example.com/resumes/omar.pdf', 'Reviewed');
GO

INSERT INTO SavedJobs (ApplicantId, JobId)
VALUES
(1, 2),
(2, 1),
(2, 3);
GO

INSERT INTO Skills (SkillName)
VALUES
('Angular'),
('TypeScript'),
('ASP.NET Core'),
('SQL Server'),
('HTML'),
('CSS'),
('Figma'),
('Git');
GO

INSERT INTO ApplicantSkills (ApplicantId, SkillId)
VALUES
(1, 1),
(1, 2),
(1, 5),
(1, 6),
(2, 3),
(2, 4),
(2, 8);
GO

INSERT INTO Notifications (UserId, Title, Message)
VALUES
(2, 'Application Submitted', 'Your application for Junior Angular Developer was submitted successfully.'),
(3, 'Application Reviewed', 'Your application for .NET Backend Developer Intern was reviewed.'),
(4, 'New Application', 'Mariam Adel applied to Junior Angular Developer.');
GO

CREATE VIEW vw_JobDetails AS
SELECT
    j.Id AS JobId,
    j.Title,
    j.Description,
    j.Responsibilities,
    j.Qualifications,
    j.Benefits,
    j.Location,
    j.JobType,
    j.WorkMode,
    j.MinSalary,
    j.MaxSalary,
    j.Status,
    j.PostedAt,
    j.Deadline,
    c.Id AS CompanyId,
    c.CompanyName,
    c.Industry,
    c.LogoUrl,
    c.Website
FROM Jobs j
INNER JOIN Companies c ON j.CompanyId = c.Id;
GO

CREATE VIEW vw_ApplicationDetails AS
SELECT
    a.Id AS ApplicationId,
    a.Status AS ApplicationStatus,
    a.CoverLetter,
    a.ResumeUrl,
    a.AppliedAt,
    ap.Id AS ApplicantId,
    u.FullName AS ApplicantName,
    u.Email AS ApplicantEmail,
    ap.Phone,
    ap.Location AS ApplicantLocation,
    ap.YearsOfExperience,
    j.Id AS JobId,
    j.Title AS JobTitle,
    j.JobType,
    j.WorkMode,
    c.Id AS CompanyId,
    c.CompanyName
FROM JobApplications a
INNER JOIN Applicants ap ON a.ApplicantId = ap.Id
INNER JOIN Users u ON ap.UserId = u.Id
INNER JOIN Jobs j ON a.JobId = j.Id
INNER JOIN Companies c ON j.CompanyId = c.Id;
GO

SELECT * FROM Users;
SELECT * FROM Applicants;
SELECT * FROM Companies;
SELECT * FROM Jobs;
SELECT * FROM JobApplications;
SELECT * FROM SavedJobs;
SELECT * FROM vw_JobDetails;
SELECT * FROM vw_ApplicationDetails;
GO
