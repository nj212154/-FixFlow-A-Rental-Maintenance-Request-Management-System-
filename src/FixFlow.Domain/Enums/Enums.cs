namespace FixFlow.Domain.Enums;

public enum UserRole { Tenant = 0, Admin = 1 }

public enum RequestStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    InProgress = 3,
    Completed = 4
}

public enum RequestPriority { Low = 0, Medium = 1, High = 2, Urgent = 3 }