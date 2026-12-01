namespace rab.Model.Enums;

/// <summary>
/// String values for PostingOrderDetail.JoinStatus — the per-member joining
/// state on a posting order. Nullable on the column; set as the member moves
/// through joining. Cancel is applied from the Pending Posting Joining page
/// once a posting order is approved (members can no longer be removed).
/// </summary>
public static class PostingJoinStatus
{
    public const string Pending  = "Pending";
    public const string Received = "Received";
    public const string Cancel   = "Cancel";
}
