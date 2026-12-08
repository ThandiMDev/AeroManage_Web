using AeroManage.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AeroManage.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Passenger> Passengers => Set<Passenger>();
    public DbSet<Airport> Airports => Set<Airport>();
    public DbSet<AircraftType> AircraftTypes => Set<AircraftType>();
    public DbSet<Aircraft> Aircraft => Set<Aircraft>();
    public DbSet<Flight> Flights => Set<Flight>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<CaseCategory> CaseCategories => Set<CaseCategory>();
    public DbSet<CustomerCase> CustomerCases => Set<CustomerCase>();
    public DbSet<CaseResponse> CaseResponses => Set<CaseResponse>();
    public DbSet<LostItem> LostItems => Set<LostItem>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<FlightStatus> FlightStatuses => Set<FlightStatus>();
    public DbSet<BookingStatus> BookingStatuses => Set<BookingStatus>();
    public DbSet<CaseStatus> CaseStatuses => Set<CaseStatus>();
    public DbSet<LostItemStatus> LostItemStatuses => Set<LostItemStatus>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        ConfigureLookups(b);
        ConfigurePassengers(b);
        ConfigureFleetAndFlights(b);
        ConfigureBookings(b);
        ConfigureCustomerService(b);
        ConfigureLostAndFound(b);
        ConfigureAuditLogs(b);

        // No cascading deletes anywhere in our own tables (matches the SQL design).
        foreach (var fk in b.Model.GetEntityTypes()
                     .Where(e => e.ClrType.Namespace == typeof(Passenger).Namespace)
                     .SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }

    private static void ConfigureLookups(ModelBuilder b)
    {
        b.Entity<FlightStatus>(e =>
        {
            e.Property(x => x.FlightStatusId).ValueGeneratedNever();
            e.Property(x => x.Name).HasMaxLength(30).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
            e.HasData(
                new FlightStatus { FlightStatusId = 1, Name = "Scheduled" },
                new FlightStatus { FlightStatusId = 2, Name = "Boarding" },
                new FlightStatus { FlightStatusId = 3, Name = "Departed" },
                new FlightStatus { FlightStatusId = 4, Name = "Delayed" },
                new FlightStatus { FlightStatusId = 5, Name = "Cancelled" },
                new FlightStatus { FlightStatusId = 6, Name = "Arrived" });
        });

        b.Entity<BookingStatus>(e =>
        {
            e.Property(x => x.BookingStatusId).ValueGeneratedNever();
            e.Property(x => x.Name).HasMaxLength(30).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
            e.HasData(
                new BookingStatus { BookingStatusId = 1, Name = "Confirmed" },
                new BookingStatus { BookingStatusId = 2, Name = "Cancelled" });
        });

        b.Entity<CaseStatus>(e =>
        {
            e.Property(x => x.CaseStatusId).ValueGeneratedNever();
            e.Property(x => x.Name).HasMaxLength(30).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
            e.HasData(
                new CaseStatus { CaseStatusId = 1, Name = "Open" },
                new CaseStatus { CaseStatusId = 2, Name = "In Progress" },
                new CaseStatus { CaseStatusId = 3, Name = "Resolved" },
                new CaseStatus { CaseStatusId = 4, Name = "Closed" });
        });

        b.Entity<LostItemStatus>(e =>
        {
            e.Property(x => x.LostItemStatusId).ValueGeneratedNever();
            e.Property(x => x.Name).HasMaxLength(30).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
            e.HasData(
                new LostItemStatus { LostItemStatusId = 1, Name = "Reported Lost" },
                new LostItemStatus { LostItemStatusId = 2, Name = "Found" },
                new LostItemStatus { LostItemStatusId = 3, Name = "Matched" },
                new LostItemStatus { LostItemStatusId = 4, Name = "Collected" },
                new LostItemStatus { LostItemStatusId = 5, Name = "Unclaimed" });
        });

        b.Entity<CaseCategory>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(80).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
            e.HasData(
                new CaseCategory { CaseCategoryId = 1, Name = "Baggage" },
                new CaseCategory { CaseCategoryId = 2, Name = "Delays and Cancellations" },
                new CaseCategory { CaseCategoryId = 3, Name = "Staff Service" },
                new CaseCategory { CaseCategoryId = 4, Name = "Booking Issues" },
                new CaseCategory { CaseCategoryId = 5, Name = "Facilities" },
                new CaseCategory { CaseCategoryId = 6, Name = "General Enquiry" });
        });
    }

    private static void ConfigurePassengers(ModelBuilder b)
    {
        b.Entity<Passenger>(e =>
        {
            e.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
            e.Property(x => x.LastName).HasMaxLength(100).IsRequired();
            e.Property(x => x.Email).HasMaxLength(256);
            e.Property(x => x.Phone).HasMaxLength(30);
            e.Property(x => x.Nationality).HasMaxLength(80).IsRequired();
            e.Property(x => x.PassportNumber).HasMaxLength(30).IsRequired();
            e.HasIndex(x => x.PassportNumber).IsUnique();
            e.HasIndex(x => new { x.LastName, x.FirstName });
            e.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedByUserId);
        });
    }

    private static void ConfigureFleetAndFlights(ModelBuilder b)
    {
        b.Entity<Airport>(e =>
        {
            e.Property(x => x.IataCode).HasMaxLength(3).IsFixedLength().IsRequired();
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.City).HasMaxLength(100).IsRequired();
            e.Property(x => x.Country).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.IataCode).IsUnique();
        });

        b.Entity<AircraftType>(e =>
        {
            e.Property(x => x.Manufacturer).HasMaxLength(80).IsRequired();
            e.Property(x => x.Model).HasMaxLength(80).IsRequired();
            e.HasIndex(x => new { x.Manufacturer, x.Model }).IsUnique();
        });

        b.Entity<Aircraft>(e =>
        {
            e.Property(x => x.RegistrationNumber).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.RegistrationNumber).IsUnique();
            e.HasOne(x => x.AircraftType).WithMany().HasForeignKey(x => x.AircraftTypeId);
            e.ToTable(t => t.HasCheckConstraint("CK_Aircraft_SeatCapacity", "[SeatCapacity] > 0"));
        });

        b.Entity<Flight>(e =>
        {
            e.Property(x => x.FlightNumber).HasMaxLength(10).IsRequired();
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasIndex(x => new { x.FlightNumber, x.DepartureUtc }).IsUnique();
            e.HasIndex(x => x.DepartureUtc);
            e.HasOne(x => x.DepartureAirport).WithMany().HasForeignKey(x => x.DepartureAirportId);
            e.HasOne(x => x.ArrivalAirport).WithMany().HasForeignKey(x => x.ArrivalAirportId);
            e.HasOne(x => x.Aircraft).WithMany().HasForeignKey(x => x.AircraftId);
            e.HasOne(x => x.FlightStatus).WithMany().HasForeignKey(x => x.FlightStatusId);
            e.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedByUserId);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Flights_Times", "[ArrivalUtc] > [DepartureUtc]");
                t.HasCheckConstraint("CK_Flights_Airports", "[DepartureAirportId] <> [ArrivalAirportId]");
            });
        });
    }

    private static void ConfigureBookings(ModelBuilder b)
    {
        b.Entity<Booking>(e =>
        {
            e.Property(x => x.BookingReference).HasMaxLength(6).IsFixedLength().IsRequired();
            e.Property(x => x.CancellationReason).HasMaxLength(300);
            e.HasIndex(x => x.BookingReference).IsUnique();

            // One ACTIVE (Confirmed) booking per passenger per flight
            e.HasIndex(x => new { x.PassengerId, x.FlightId })
                .IsUnique()
                .HasFilter("[BookingStatusId] = 1");

            e.HasOne(x => x.Passenger).WithMany(p => p.Bookings).HasForeignKey(x => x.PassengerId);
            e.HasOne(x => x.Flight).WithMany(f => f.Bookings).HasForeignKey(x => x.FlightId);
            e.HasOne(x => x.BookingStatus).WithMany().HasForeignKey(x => x.BookingStatusId);
            e.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedByUserId);

            e.ToTable(t => t.HasCheckConstraint("CK_Bookings_CancelState",
                "([BookingStatusId] = 1 AND [CancelledAt] IS NULL) OR ([BookingStatusId] = 2 AND [CancelledAt] IS NOT NULL)"));
        });
    }

    private static void ConfigureCustomerService(ModelBuilder b)
    {
        b.Entity<CustomerCase>(e =>
        {
            e.HasKey(x => x.CaseId);
            e.Property(x => x.CaseNumber).HasMaxLength(20).IsRequired();
            e.Property(x => x.CaseType).HasConversion<string>().HasMaxLength(10);
            e.Property(x => x.Subject).HasMaxLength(200).IsRequired();
            e.Property(x => x.Description).HasMaxLength(2000).IsRequired();
            e.Property(x => x.Resolution).HasMaxLength(2000);
            e.HasIndex(x => x.CaseNumber).IsUnique();
            e.HasIndex(x => new { x.CaseStatusId, x.AssignedToUserId });

            e.HasOne(x => x.CaseCategory).WithMany().HasForeignKey(x => x.CaseCategoryId);
            e.HasOne(x => x.Passenger).WithMany().HasForeignKey(x => x.PassengerId);
            e.HasOne(x => x.Booking).WithMany().HasForeignKey(x => x.BookingId);
            e.HasOne(x => x.CaseStatus).WithMany().HasForeignKey(x => x.CaseStatusId);
            e.HasOne(x => x.AssignedToUser).WithMany().HasForeignKey(x => x.AssignedToUserId);
            e.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedByUserId);

            e.ToTable(t => t.HasCheckConstraint("CK_Cases_Type", "[CaseType] IN ('Enquiry','Complaint')"));
        });

        b.Entity<CaseResponse>(e =>
        {
            e.Property(x => x.ResponseText).HasMaxLength(2000).IsRequired();
            e.HasOne(x => x.Case).WithMany(c => c.Responses).HasForeignKey(x => x.CaseId);
            e.HasOne(x => x.RespondedByUser).WithMany().HasForeignKey(x => x.RespondedByUserId);
        });
    }

    private static void ConfigureLostAndFound(ModelBuilder b)
    {
        b.Entity<LostItem>(e =>
        {
            e.Property(x => x.ReferenceNumber).HasMaxLength(20).IsRequired();
            e.Property(x => x.ReportType).HasConversion<string>().HasMaxLength(5);
            e.Property(x => x.ItemName).HasMaxLength(120).IsRequired();
            e.Property(x => x.Description).HasMaxLength(1000);
            e.Property(x => x.LocationDescription).HasMaxLength(200).IsRequired();
            e.Property(x => x.CollectedByName).HasMaxLength(150);
            e.Property(x => x.CollectionNotes).HasMaxLength(500);
            e.HasIndex(x => x.ReferenceNumber).IsUnique();

            e.HasOne(x => x.LostItemStatus).WithMany().HasForeignKey(x => x.LostItemStatusId);
            e.HasOne(x => x.Passenger).WithMany().HasForeignKey(x => x.PassengerId);
            e.HasOne(x => x.RecordedByUser).WithMany().HasForeignKey(x => x.RecordedByUserId);

            e.ToTable(t => t.HasCheckConstraint("CK_LostItems_Type", "[ReportType] IN ('Lost','Found')"));
        });
    }

    private static void ConfigureAuditLogs(ModelBuilder b)
    {
        b.Entity<AuditLog>(e =>
        {
            e.Property(x => x.Action).HasMaxLength(50).IsRequired();
            e.Property(x => x.EntityName).HasMaxLength(50).IsRequired();
            e.Property(x => x.EntityId).HasMaxLength(50);
            e.Property(x => x.Details).HasMaxLength(1000);
            e.HasIndex(x => new { x.EntityName, x.EntityId });
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        });
    }
}