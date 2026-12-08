namespace AeroManage.Models;

public class AircraftType
{
    public int AircraftTypeId { get; set; }
    public string Manufacturer { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
}

public class Aircraft
{
    public int AircraftId { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public int AircraftTypeId { get; set; }
    public AircraftType? AircraftType { get; set; }
    public int SeatCapacity { get; set; }
    public bool IsActive { get; set; } = true;
}