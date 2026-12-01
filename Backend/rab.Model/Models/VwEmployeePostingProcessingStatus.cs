#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only view: per-employee New Posting and Inter Posting processing status.
/// NULL step means the employee is not in any active flow or the flow is complete.
/// </summary>
[Table("vw_EmployeePostingProcessingStatus")]
public class VwEmployeePostingProcessingStatus
{
    public int EmployeeId { get; set; }
    public string NewPostingStep { get; set; }
    public string NewPostingNoteSheetNo { get; set; }
    public string NewPostingNoteSheetStatus { get; set; }
    public bool NewPostingForceOrderGenerated { get; set; }
    public bool NewPostingForceOrderApproved { get; set; }
    public bool NewPostingOrderReceived { get; set; }
    public string InterPostingStep { get; set; }
    public string InterPostingNoteSheetNo { get; set; }
    public string InterPostingNoteSheetStatus { get; set; }
    public bool InterPostingForceOrderGenerated { get; set; }
    public bool InterPostingForceOrderApproved { get; set; }
    public bool InterPostingOrderReceived { get; set; }
}
