namespace rab.Model.Enums;

/// <summary>
/// String values for NoteSheetInfo.CurrentStatus.
/// Represents the current step in the approval workflow.
/// Flow: Draft → Initiator → Recommender → FinalApproval → Approved | Cancel
/// </summary>
public static class NoteSheetCurrentStatus
{
    public const string Draft         = "draft";
    public const string Initiator     = "initiator";
    public const string Recommender   = "recommender";
    public const string FinalApproval = "final_approval";
    public const string Cancel        = "cancel";
}
