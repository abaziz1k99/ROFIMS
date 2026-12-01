using MediatR;
using ViewModels;

namespace Commands.ExBdLeaveClearance;

public record ApproveExBdLeaveClearanceRequest(
    int Id,
    string ApprovalNote,
    string ApprovedBy
) : IRequest<ResultViewModel>;
