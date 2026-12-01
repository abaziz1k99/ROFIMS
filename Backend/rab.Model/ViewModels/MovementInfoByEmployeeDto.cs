using System;

namespace ViewModels;

/// <summary>
/// Flat projection of <see cref="rab.Models.MovementInfo"/> for the per-employee
/// movement-history tables on the member profile page. Display strings are joined
/// in once on the server so the frontend doesn't need to load lookup tables.
/// </summary>
public class MovementInfoByEmployeeDto
{
    public int MovementId { get; set; }
    public string LetterNo { get; set; }
    public DateOnly? LetterDate { get; set; }

    /// <summary>1 = Permanent, 2 = Temporary.</summary>
    public int MovementType { get; set; }

    /// <summary>CC = 1, MO = 2, Article47Handover = 3, Article47Takeover = 4.</summary>
    public int MoveOrderType { get; set; }

    public int? MovementReasonId { get; set; }
    public string MovementReason { get; set; }
    public string MovementReasonBN { get; set; }

    public int? DestinedMotherUnitId { get; set; }
    public string DestinedMotherUnit { get; set; }
    public string DestinedMotherUnitBN { get; set; }

    public int? DestinedRABUnitId { get; set; }
    public string DestinedRABUnit { get; set; }
    public string DestinedRABUnitBN { get; set; }

    public DateOnly? DateOfRelease { get; set; }
    public DateOnly? DateOfReduce { get; set; }
    public DateOnly? HandoverDate { get; set; }
    public DateOnly? TakeoverDate { get; set; }

    /// <summary>True once a Temporary movement's return has been recorded.</summary>
    public bool IsReturned { get; set; }
    public DateOnly? ReturnDate { get; set; }
}
