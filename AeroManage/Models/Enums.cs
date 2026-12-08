namespace AeroManage.Models;

public enum FlightStatusType { Scheduled = 1, Boarding = 2, Departed = 3, Delayed = 4, Cancelled = 5, Arrived = 6 }
public enum BookingStatusType { Confirmed = 1, Cancelled = 2 }
public enum CaseStatusType { Open = 1, InProgress = 2, Resolved = 3, Closed = 4 }
public enum LostItemStatusType { ReportedLost = 1, Found = 2, Matched = 3, Collected = 4, Unclaimed = 5 }
public enum CaseKind { Enquiry, Complaint }
public enum ReportKind { Lost, Found }