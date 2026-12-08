namespace AeroManage.Models;

public class Booking
{
    public int BookingId { get; set; }
    public string BookingReference { get; set; } = string.Empty;

    public int PassengerId { get; set; }
    public Passenger? Passenger { get; set; }
    public int FlightId { get; set; }
    public Flight? Flight { get; set; }

    public int BookingStatusId { get; set; } = (int)BookingStatusType.Confirmed;
    public BookingStatus? BookingStatus { get; set; }

    public DateTime BookedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }

    public string? CreatedByUserId { get; set; }
    public ApplicationUser? CreatedByUser { get; set; }
}