namespace JamSpace.Shared.Models;

public enum RoleEnum
{
    Admin,
    Staff,
    Client
}

public enum MaintenanceStatusEnum
{
    Available,
    UnderMaintenance
}

public enum BookingSourceEnum
{
    Web,
    WalkIn,
    PhoneChat
}

public enum BookingStatusEnum
{
    Pending,
    Confirmed,
    Cancelled,
    Completed
}

public enum PaymentStatusEnum
{
    Unpaid,
    Partial,
    Paid
}
