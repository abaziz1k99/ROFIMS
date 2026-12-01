using MediatR;
using ViewModels;

namespace Commands.Posting;

public record CancelPostingOrderRequest(
    int Id,
    string CancelReason,
    string CancelledBy
) : IRequest<ResultViewModel>;
