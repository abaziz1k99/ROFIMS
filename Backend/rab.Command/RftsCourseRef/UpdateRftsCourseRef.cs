using System;
using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Commands.RftsCourseRef;

/// <summary>
/// Updates the course header. When <see cref="Members"/> is non-null the whole
/// member set is replaced by it; pass null to leave the existing members alone.
/// </summary>
public record UpdateRftsCourseRefRequest(
    int Id,
    string CourseRefNo,
    DateOnly? CourseDate,
    string Remarks = null,
    bool Status = true,
    List<RftsCourseRefMemberRequest> Members = null,
    string LastUpdatedBy = null
) : IRequest<ResultViewModel>;
