using MediatR;
using ViewModels;

namespace Commands.ExBdLeaveClearance;

public record CancelExBdLeaveClearanceRequest(
    int Id,
    string CancelReason,
    string CancelledBy
) : IRequest<ResultViewModel>;
