namespace rab.Model.Enums;

/// <summary>
/// String values for ExBdLeaveApplication.ApplicationStatus.
/// Flow: Received → Processing → Approved → Cleared
/// </summary>
public static class ExBdLeaveStatus
{
    public const string Received   = "Received";
    public const string Processing = "Processing";
    public const string Approved   = "Approved";
    public const string Cleared    = "Cleared";
}
