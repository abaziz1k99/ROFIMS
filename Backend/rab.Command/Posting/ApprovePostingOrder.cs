using MediatR;
using ViewModels;

namespace Commands.Posting;

public record ApprovePostingOrderRequest(
    int Id,
    string ApprovalNote,
    string ApprovedBy
) : IRequest<ResultViewModel>;
