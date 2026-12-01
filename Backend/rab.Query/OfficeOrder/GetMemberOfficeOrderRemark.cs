using MediatR;
using ViewModels;

namespace Queries.OfficeOrder;

/// <summary>"Formal / Clearance is given (subject)" remark for one member (member profile).</summary>
public record GetMemberOfficeOrderRemarkRequest(int EmployeeId) : IRequest<MemberOfficeOrderRemarkDto>;
