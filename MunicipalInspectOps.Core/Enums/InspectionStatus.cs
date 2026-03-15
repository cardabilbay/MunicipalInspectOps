namespace MunicipalInspectOps.Core.Enums;

/// <summary>
/// Status of an inspection case.
/// </summary>
public enum InspectionStatus
{
    Pending = 1,
    Assigned = 2,
    InProgress = 3,
    Completed = 4,
    Closed = 5,
    Cancelled = 6
}
