using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

/// <summary>
/// Rows for the "নতুন আগত সদস্যদের র‍্যাব আইডি বরাদ্দকরণ" export.
///
/// Takes the employee ids the caller already has on screen rather than
/// re-applying the page's filters server-side, so the printed roll always
/// matches exactly what the user is looking at.
/// </summary>
public record GetSupernumeraryNominalRollRequest(List<int> EmployeeIds)
    : IRequest<SupernumeraryRollDto>;
