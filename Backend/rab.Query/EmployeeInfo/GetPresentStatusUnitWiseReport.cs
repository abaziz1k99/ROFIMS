using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetPresentStatusUnitWiseReportRequest(PresentStatusUnitWiseReportRequest Request)
    : IRequest<PresentStatusUnitWiseReportResponse>;
