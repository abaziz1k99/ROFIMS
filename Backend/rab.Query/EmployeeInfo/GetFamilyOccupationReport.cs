using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetFamilyOccupationReportRequest(FamilyOccupationReportRequest Request, string? CurrentUserId = null)
    : IRequest<ScopedReportResult<FamilyOccupationReportRow>>;
