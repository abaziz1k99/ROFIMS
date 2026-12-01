namespace rab.Models;

/// <summary>
/// Posting status values for EmployeeInfo. Matches frontend enums and DB storage.
/// </summary>
public static class PostingStatus
{
    public const string Supernumerary = "Supernumerary";
    public const string Pending = "Pending";
    public const string NewPosting = "NewPosting";
    public const string Servings = "Servings";
    public const string PendingForJoining = "PendingForJoining";
    public const string ExMember = "ExMember";
}
