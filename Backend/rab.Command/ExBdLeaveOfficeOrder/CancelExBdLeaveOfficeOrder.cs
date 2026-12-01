using MediatR;
using ViewModels;

namespace Commands.ExBdLeaveOfficeOrder;

public record CancelExBdLeaveOfficeOrderRequest(
    int Id,
    string CancelReason,
    string CancelledBy
) : IRequest<ResultViewModel>;
