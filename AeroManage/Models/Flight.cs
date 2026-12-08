namespace AeroManage.Models;

public class Flight
{
    public int FlightId { get; set; }
    public string FlightNumber { get; set; } = string.Empty;

    public int DepartureAirportId { get; set; }
    public Airport? DepartureAirport { get; set; }
    public int ArrivalAirportId { get; set; }
    public Airport? ArrivalAirport { get; set; }

    public int AircraftId { get; set; }
    public Aircraft? Aircraft { get; set; }

    public DateTime DepartureUtc { get; set; }
    public DateTime ArrivalUtc { get; set; }

    public int FlightStatusId { get; set; } = (int)FlightStatusType.Scheduled;
    public FlightStatus? FlightStatus { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public string? CreatedByUserId { get; set; }
    public ApplicationUser? CreatedByUser { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}