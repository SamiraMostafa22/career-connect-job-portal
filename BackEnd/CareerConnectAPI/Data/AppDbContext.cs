using CareerConnectAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CareerConnectAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Applicant> Applicants => Set<Applicant>();
        public DbSet<Company> Companies => Set<Company>();
        public DbSet<Job> Jobs => Set<Job>();
        public DbSet<JobApplication> JobApplications => Set<JobApplication>();
        public DbSet<SavedJob> SavedJobs => Set<SavedJob>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<ApplicantSkill> ApplicantSkills => Set<ApplicantSkill>();
        public DbSet<Notification> Notifications => Set<Notification>();

        public DbSet<JobDetails> JobDetails => Set<JobDetails>();
        public DbSet<ApplicationDetails> ApplicationDetails => Set<ApplicationDetails>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Email).IsUnique();

                entity.Property(u => u.FullName).HasMaxLength(150).IsRequired();
                entity.Property(u => u.Email).HasMaxLength(150).IsRequired();
                entity.Property(u => u.PasswordHash).HasMaxLength(255).IsRequired();
                entity.Property(u => u.Role).HasMaxLength(30).IsRequired();
                entity.Property(u => u.IsActive).HasDefaultValue(true);
                entity.Property(u => u.CreatedAt).HasDefaultValueSql("GETDATE()");
            });

            modelBuilder.Entity<Applicant>(entity =>
            {
                entity.ToTable("Applicants");
                entity.HasKey(a => a.Id);
                entity.HasIndex(a => a.UserId).IsUnique();

                entity.Property(a => a.ExpectedSalary).HasColumnType("decimal(12,2)");

                entity.HasOne(a => a.User)
                    .WithOne(u => u.Applicant)
                    .HasForeignKey<Applicant>(a => a.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Company>(entity =>
            {
                entity.ToTable("Companies");
                entity.HasKey(c => c.Id);
                entity.HasIndex(c => c.UserId).IsUnique();

                entity.Property(c => c.CompanyName).HasMaxLength(150).IsRequired();

                entity.HasOne(c => c.User)
                    .WithOne(u => u.Company)
                    .HasForeignKey<Company>(c => c.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Job>(entity =>
            {
                entity.ToTable("Jobs");
                entity.HasKey(j => j.Id);

                entity.Property(j => j.Title).HasMaxLength(150).IsRequired();
                entity.Property(j => j.Description).IsRequired();
                entity.Property(j => j.Location).HasMaxLength(150).IsRequired();
                entity.Property(j => j.JobType).HasMaxLength(50).IsRequired();
                entity.Property(j => j.WorkMode).HasMaxLength(50).IsRequired();
                entity.Property(j => j.Status).HasMaxLength(30).HasDefaultValue("Open");
                entity.Property(j => j.PostedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(j => j.MinSalary).HasColumnType("decimal(12,2)");
                entity.Property(j => j.MaxSalary).HasColumnType("decimal(12,2)");

                entity.HasOne(j => j.Company)
                    .WithMany(c => c.Jobs)
                    .HasForeignKey(j => j.CompanyId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<JobApplication>(entity =>
            {
                entity.ToTable("JobApplications");
                entity.HasKey(a => a.Id);

                entity.Property(a => a.Status).HasMaxLength(30).HasDefaultValue("Submitted");
                entity.Property(a => a.AppliedAt).HasDefaultValueSql("GETDATE()");

                entity.HasIndex(a => new { a.ApplicantId, a.JobId }).IsUnique();

                entity.HasOne(a => a.Job)
                    .WithMany(j => j.JobApplications)
                    .HasForeignKey(a => a.JobId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(a => a.Applicant)
                    .WithMany(ap => ap.JobApplications)
                    .HasForeignKey(a => a.ApplicantId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<SavedJob>(entity =>
            {
                entity.ToTable("SavedJobs");
                entity.HasKey(s => s.Id);

                entity.Property(s => s.SavedAt).HasDefaultValueSql("GETDATE()");

                entity.HasIndex(s => new { s.ApplicantId, s.JobId }).IsUnique();

                entity.HasOne(s => s.Applicant)
                    .WithMany(a => a.SavedJobs)
                    .HasForeignKey(s => s.ApplicantId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(s => s.Job)
                    .WithMany(j => j.SavedJobs)
                    .HasForeignKey(s => s.JobId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<Skill>(entity =>
            {
                entity.ToTable("Skills");
                entity.HasKey(s => s.Id);
                entity.HasIndex(s => s.SkillName).IsUnique();
                entity.Property(s => s.SkillName).HasMaxLength(100).IsRequired();
            });

            modelBuilder.Entity<ApplicantSkill>(entity =>
            {
                entity.ToTable("ApplicantSkills");
                entity.HasKey(s => s.Id);
                entity.HasIndex(s => new { s.ApplicantId, s.SkillId }).IsUnique();

                entity.HasOne(s => s.Applicant)
                    .WithMany(a => a.ApplicantSkills)
                    .HasForeignKey(s => s.ApplicantId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(s => s.Skill)
                    .WithMany(sk => sk.ApplicantSkills)
                    .HasForeignKey(s => s.SkillId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Notification>(entity =>
            {
                entity.ToTable("Notifications");
                entity.HasKey(n => n.Id);
                entity.Property(n => n.Title).HasMaxLength(150).IsRequired();
                entity.Property(n => n.Message).HasMaxLength(500).IsRequired();
                entity.Property(n => n.IsRead).HasDefaultValue(false);
                entity.Property(n => n.CreatedAt).HasDefaultValueSql("GETDATE()");

                entity.HasOne(n => n.User)
                    .WithMany(u => u.Notifications)
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<JobDetails>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("vw_JobDetails");
                entity.Property(e => e.MinSalary).HasColumnType("decimal(12,2)");
                entity.Property(e => e.MaxSalary).HasColumnType("decimal(12,2)");
            });

            modelBuilder.Entity<ApplicationDetails>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("vw_ApplicationDetails");
            });
        }
    }
}
