namespace AeroManage.Models;

public class LostItem
{
    public int LostItemId { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public ReportKind ReportType { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string LocationDescription { get; set; } = string.Empty;
    public DateOnly DateLostOrFound { get; set; }

    public int LostItemStatusId { get; set; } = (int)LostItemStatusType.ReportedLost;
    public LostItemStatus? LostItemStatus { get; set; }

    public int? PassengerId { get; set; }
    public Passenger? Passenger { get; set; }

    public string? CollectedByName { get; set; }
    public DateTime? CollectedAt { get; set; }
    public string? CollectionNotes { get; set; }

    public string? RecordedByUserId { get; set; }
    public ApplicationUser? RecordedByUser { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}