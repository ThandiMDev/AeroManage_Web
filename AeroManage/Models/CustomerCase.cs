namespace AeroManage.Models;

public class CustomerCase
{
    public int CaseId { get; set; }
    public string CaseNumber { get; set; } = string.Empty;
    public CaseKind CaseType { get; set; }

    public int CaseCategoryId { get; set; }
    public CaseCategory? CaseCategory { get; set; }

    public int? PassengerId { get; set; }
    public Passenger? Passenger { get; set; }
    public int? BookingId { get; set; }
    public Booking? Booking { get; set; }

    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public int CaseStatusId { get; set; } = (int)CaseStatusType.Open;
    public CaseStatus? CaseStatus { get; set; }

    public string? AssignedToUserId { get; set; }
    public ApplicationUser? AssignedToUser { get; set; }
    public string? CreatedByUserId { get; set; }
    public ApplicationUser? CreatedByUser { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }
    public string? Resolution { get; set; }

    public ICollection<CaseResponse> Responses { get; set; } = new List<CaseResponse>();
}

public class CaseResponse
{
    public int CaseResponseId { get; set; }
    public int CaseId { get; set; }
    public CustomerCase? Case { get; set; }
    public string ResponseText { get; set; } = string.Empty;
    public string? RespondedByUserId { get; set; }
    public ApplicationUser? RespondedByUser { get; set; }
    public DateTime RespondedAt { get; set; } = DateTime.UtcNow;
}