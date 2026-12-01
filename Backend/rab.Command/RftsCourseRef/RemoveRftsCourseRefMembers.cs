using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Commands.RftsCourseRef;

/// <summary>Drop selected employees from a course without touching the header.</summary>
public record RemoveRftsCourseRefMembersRequest(
    int RftsCourseRefId,
    List<int> EmployeeIds
) : IRequest<ResultViewModel>;
