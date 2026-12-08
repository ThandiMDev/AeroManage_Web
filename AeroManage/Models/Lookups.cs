namespace AeroManage.Models;

public class FlightStatus
{
    public int FlightStatusId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class BookingStatus
{
    public int BookingStatusId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CaseStatus
{
    public int CaseStatusId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class LostItemStatus
{
    public int LostItemStatusId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CaseCategory
{
    public int CaseCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
}