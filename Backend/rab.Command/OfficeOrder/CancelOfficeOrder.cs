using MediatR;
using ViewModels;

namespace Commands.OfficeOrder;

public record CancelOfficeOrderRequest(
    int Id,
    string CancelReason,
    string CancelledBy
) : IRequest<ResultViewModel>;
