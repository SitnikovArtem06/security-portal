namespace SecurityPortal.Domain;

public enum UserRole { Customer, Operator, Administrator }
public enum ObjectKind { WholeOrganization, Branch, InformationSystem, AutomatedSystem, Other }
public enum ServiceType { RoadMap, Audit, Pentest, PerimeterMonitoring, SecurityImplementation, SecurityDesign }
public enum ServiceStatus { Draft, AwaitingCustomerApproval, ReturnedForRevision, Approved, Rejected }

public class Organization
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Inn { get; set; }
    public string? Region { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class User
{
    public Guid Id { get; set; }
    public Guid? OrganizationId { get; set; }
    public required string ExternalSubject { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public UserRole Role { get; set; }
    public string PreferredLocale { get; set; } = "ru";
    public DateTimeOffset CreatedAt { get; set; }
}

public class ProtectedObject
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Name { get; set; }
    public ObjectKind Kind { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class QuestionnaireSubmission
{
    public Guid Id { get; set; }
    public Guid ProtectedObjectId { get; set; }
    public required string QuestionnaireCode { get; set; }
    public Guid SubmittedByUserId { get; set; }
    public DateTimeOffset SubmittedAt { get; set; }
}

public class Answer
{
    public Guid Id { get; set; }
    public Guid SubmissionId { get; set; }
    public required string QuestionCode { get; set; }
    public required string Value { get; set; }
}

public class ObjectBaseValue
{
    public Guid Id { get; set; }
    public Guid ProtectedObjectId { get; set; }
    public required string BaseValueCode { get; set; }
    public decimal Value { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public class SecurityScore
{
    public Guid Id { get; set; }
    public Guid ProtectedObjectId { get; set; }
    public int Value { get; set; }
    public DateTimeOffset CalculatedAt { get; set; }
}

public class ServiceOrder
{
    public Guid Id { get; set; }
    public Guid ProtectedObjectId { get; set; }
    public ServiceType Type { get; set; }
    public ServiceStatus Status { get; set; }
    public Guid OrderedByUserId { get; set; }
    public decimal? BudgetLimit { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public List<RoadMapStep> Steps { get; set; } = [];
    public List<ServiceAttachment> Attachments { get; set; } = [];
    public List<ServiceComment> Comments { get; set; } = [];
}

public class RoadMapStep
{
    public Guid Id { get; set; }
    public Guid ServiceId { get; set; }
    public required string StepCode { get; set; }
    public decimal EstimatedCost { get; set; }
    public int Order { get; set; }
    public Guid? DependsOnStepId { get; set; }
}

public class ServiceAttachment
{
    public Guid Id { get; set; }
    public Guid ServiceId { get; set; }
    public required string FileName { get; set; }
    public required string ContentType { get; set; }
    public long SizeBytes { get; set; }
    public required string StoragePath { get; set; }
    public Guid UploadedByUserId { get; set; }
    public DateTimeOffset UploadedAt { get; set; }
}

public class ServiceComment
{
    public Guid Id { get; set; }
    public Guid ServiceId { get; set; }
    public Guid? StepId { get; set; }
    public string? StepTitleSnapshot { get; set; }
    public Guid AuthorUserId { get; set; }
    public required string Text { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
