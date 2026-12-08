namespace AeroManage.Constants;

public static class Roles
{
    public const string Administrator = "Administrator";
    public const string AirportStaff = "AirportStaff";
    public const string CustomerService = "CustomerService";

    // Handy combinations for [Authorize(Roles = ...)]
    public const string AdminOrStaff = Administrator + "," + AirportStaff;
    public const string AdminOrCustomerService = Administrator + "," + CustomerService;

    public static readonly string[] All = { Administrator, AirportStaff, CustomerService };
}