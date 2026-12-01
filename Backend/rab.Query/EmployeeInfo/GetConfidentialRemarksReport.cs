using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetConfidentialRemarksReportRequest(ConfidentialRemarksReportRequest Request)
    : IRequest<ScopedReportResult<Dictionary<string, object>>>
{
    public string? CurrentUserId { get; init; }
}