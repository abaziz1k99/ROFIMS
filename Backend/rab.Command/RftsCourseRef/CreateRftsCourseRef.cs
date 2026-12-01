using System;
using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Commands.RftsCourseRef;

public record CreateRftsCourseRefRequest(
    string CourseRefNo,
    DateOnly? CourseDate,
    string Remarks = null,
    bool Status = true,
    List<RftsCourseRefMemberRequest> Members = null,
    string CreatedBy = null
) : IRequest<ResultViewModel>;

/// <summary>
/// A member picked onto the course. Display fields are snapshotted from the
/// selection grid, same as the draft-course flow.
/// </summary>
public class RftsCourseRefMemberRequest
{
    public int EmployeeId { get; set; }
    public string ServiceId { get; set; }
    public string RabId { get; set; }
    public string FullNameEN { get; set; }
    public string RankName { get; set; }
    public string CorpsName { get; set; }
    public string TradeName { get; set; }
    public string MotherUnitName { get; set; }
}
