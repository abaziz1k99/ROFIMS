using System;

namespace ViewModels;

/// <summary>
/// Payload for recording the return of a Temporary movement.
/// </summary>
public class RecordMovementReturnRequest
{
    public int MovementId { get; set; }

    /// <summary>Date the person returned.</summary>
    public DateOnly? ReturnDate { get; set; }

    /// <summary>Free-text return details.</summary>
    public string ReturnDetails { get; set; }

    /// <summary>Free-text return remark.</summary>
    public string ReturnRemark { get; set; }

    /// <summary>JSON array of attached file references: [{ "fileId", "fileName" }, ...].</summary>
    public string ReturnFiles { get; set; }

    public string LastUpdatedBy { get; set; }
}
