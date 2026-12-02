using SecurityPortal.Domain;
using Microsoft.EntityFrameworkCore;

namespace SecurityPortal.Infrastructure;

public class PortalDbContext(DbContextOptions<PortalDbContext> options) : DbContext(options)
{
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<User> Users => Set<User>();
    public DbSet<ProtectedObject> ProtectedObjects => Set<ProtectedObject>();
    public DbSet<QuestionnaireSubmission> QuestionnaireSubmissions => Set<QuestionnaireSubmission>();
    public DbSet<Answer> Answers => Set<Answer>();
    public DbSet<ObjectBaseValue> ObjectBaseValues => Set<ObjectBaseValue>();
    public DbSet<SecurityScore> SecurityScores => Set<SecurityScore>();
    public DbSet<ServiceOrder> Services => Set<ServiceOrder>();
    public DbSet<RoadMapStep> RoadMapSteps => Set<RoadMapStep>();
    public DbSet<ServiceAttachment> Attachments => Set<ServiceAttachment>();
    public DbSet<ServiceComment> Comments => Set<ServiceComment>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Organization>(e =>
        {
            e.ToTable("Organizations");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(300);
            e.Property(x => x.Inn).HasMaxLength(12);
            e.Property(x => x.Region).HasMaxLength(200);
        });
        model.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.Id);
            e.HasOne<Organization>().WithMany().HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ExternalSubject).IsRequired().HasMaxLength(200);
            e.HasIndex(x => x.ExternalSubject).IsUnique();
            e.Property(x => x.FullName).IsRequired().HasMaxLength(200);
            e.Property(x => x.Email).IsRequired().HasMaxLength(320);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Role).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.PreferredLocale).IsRequired().HasMaxLength(2).HasDefaultValue("ru");
        });
        model.Entity<ProtectedObject>(e =>
        {
            e.ToTable("ProtectedObjects");
            e.HasKey(x => x.Id);
            e.HasOne<Organization>().WithMany().HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.OrganizationId);
            e.Property(x => x.Name).IsRequired().HasMaxLength(300);
            e.Property(x => x.Kind).HasConversion<string>().HasMaxLength(40);
            e.Property(x => x.Description).HasMaxLength(2000);
        });
        model.Entity<QuestionnaireSubmission>(e =>
        {
            e.ToTable("QuestionnaireSubmissions");
            e.HasKey(x => x.Id);
            e.HasOne<ProtectedObject>().WithMany().HasForeignKey(x => x.ProtectedObjectId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.SubmittedByUserId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.QuestionnaireCode).IsRequired().HasMaxLength(100);
            e.HasIndex(x => new { x.ProtectedObjectId, x.SubmittedAt });
        });
        model.Entity<Answer>(e =>
        {
            e.ToTable("Answers");
            e.HasKey(x => x.Id);
            e.HasOne<QuestionnaireSubmission>().WithMany().HasForeignKey(x => x.SubmissionId).OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.QuestionCode).IsRequired().HasMaxLength(100);
            e.Property(x => x.Value).HasColumnType("jsonb").IsRequired();
            e.HasIndex(x => new { x.SubmissionId, x.QuestionCode }).IsUnique();
        });
        model.Entity<ObjectBaseValue>(e =>
        {
            e.ToTable("ObjectBaseValues");
            e.HasKey(x => x.Id);
            e.HasOne<ProtectedObject>().WithMany().HasForeignKey(x => x.ProtectedObjectId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.BaseValueCode).IsRequired().HasMaxLength(100);
            e.HasIndex(x => new { x.ProtectedObjectId, x.BaseValueCode }).IsUnique();
        });
        model.Entity<SecurityScore>(e =>
        {
            e.ToTable("SecurityScores");
            e.HasKey(x => x.Id);
            e.HasOne<ProtectedObject>().WithMany().HasForeignKey(x => x.ProtectedObjectId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.ProtectedObjectId, x.CalculatedAt });
        });
        model.Entity<ServiceOrder>(e =>
        {
            e.ToTable("Services");
            e.HasKey(x => x.Id);
            e.HasOne<ProtectedObject>().WithMany().HasForeignKey(x => x.ProtectedObjectId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.OrderedByUserId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Type).HasConversion<string>().HasMaxLength(40);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(40);
            e.Property(x => x.BudgetLimit).HasPrecision(16, 2);
            e.HasIndex(x => new { x.ProtectedObjectId, x.Type })
                .IsUnique().HasFilter("\"Status\" NOT IN ('Approved', 'Rejected')");
            e.HasMany(x => x.Steps).WithOne().HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Attachments).WithOne().HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Comments).WithOne().HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Cascade);
        });
        model.Entity<RoadMapStep>(e =>
        {
            e.ToTable("RoadMapSteps");
            e.HasKey(x => x.Id);
            e.Property(x => x.StepCode).IsRequired().HasMaxLength(100);
            e.Property(x => x.EstimatedCost).HasPrecision(16, 2);
            e.HasIndex(x => new { x.ServiceId, x.Order });
            e.HasOne<RoadMapStep>().WithMany().HasForeignKey(x => x.DependsOnStepId).OnDelete(DeleteBehavior.SetNull);
        });
        model.Entity<ServiceAttachment>(e =>
        {
            e.ToTable("Attachments");
            e.HasKey(x => x.Id);
            e.Property(x => x.FileName).IsRequired().HasMaxLength(255);
            e.Property(x => x.ContentType).IsRequired().HasMaxLength(200);
            e.Property(x => x.StoragePath).IsRequired().HasMaxLength(100);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.UploadedByUserId).OnDelete(DeleteBehavior.Restrict);
        });
        model.Entity<ServiceComment>(e =>
        {
            e.ToTable("Comments");
            e.HasKey(x => x.Id);
            e.Property(x => x.Text).IsRequired().HasMaxLength(4000);
            e.Property(x => x.StepTitleSnapshot).HasMaxLength(300);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.AuthorUserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<RoadMapStep>().WithMany().HasForeignKey(x => x.StepId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
