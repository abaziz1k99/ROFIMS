using MediatR;
using ViewModels;

namespace Commands.ExBdLeaveOfficeOrder;

public record ApproveExBdLeaveOfficeOrderRequest(
    int Id,
    string ApprovalNote,
    string ApprovedBy
) : IRequest<ResultViewModel>;
