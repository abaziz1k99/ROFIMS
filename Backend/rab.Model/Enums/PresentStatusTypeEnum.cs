namespace rab.Model.Enums;

/// <summary>
/// Values for <see cref="rab.Models.PresentStatusInfo.PresentStatusType"/>.
/// Must stay in sync with the frontend PresentStatusType enum (src/app/models/enums.ts).
/// </summary>
public static class PresentStatusType
{
    public const string OnDuty               = "OnDuty";
    public const string RegularPostingOut    = "RegularPostingOut";
    public const string RTUOnDisciplineIssue = "RTUOnDisciplineIssue";
    public const string Deceased             = "Deceased";
    public const string Absent               = "Absent";
    public const string Arrested             = "Arrested";
    public const string BackFromArrested     = "BackFromArrested";
    public const string BackFromAbsent       = "BackFromAbsent";
}
