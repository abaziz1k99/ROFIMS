using System.Text.Json.Serialization;
using rab.Model.Enums;

namespace rab.Models;

/// <summary>
/// One element of the RecommendersJson array stored in NoteSheetInfo.
/// </summary>
public class RecommenderJson
{
    [JsonPropertyName("recomender_no")]
    public int RecomenderNo { get; set; }

    [JsonPropertyName("recomender_id")]
    public int RecomenderId { get; set; }

    /// <summary>pending | approve | cancel</summary>
    [JsonPropertyName("recomender_status")]
    public string RecomenderStatus { get; set; } = ApprovalStatus.Pending;

    [JsonPropertyName("recomender_approve_remark")]
    public string RecomenderApproveRemark { get; set; }

    [JsonPropertyName("recomender_cancel_remark")]
    public string RecomenderCancelRemark { get; set; }

    [JsonPropertyName("recomender_approved_date")]
    public DateTimeOffset? RecomenderApprovedDate { get; set; }

    /// <summary>
    /// Frozen name/rank/appointment of this recommender, captured when they approve.
    /// Null while pending → consumers fall back to the live employee record.
    /// </summary>
    [JsonPropertyName("signatory_snapshot")]
    public SignatorySnapshot SignatorySnapshot { get; set; }
}
