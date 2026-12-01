using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetPresentStatusByMotherOrgReportRequest(PresentStatusByMotherOrgReportRequest Request)
    : IRequest<PresentStatusByMotherOrgReportResponse>;
