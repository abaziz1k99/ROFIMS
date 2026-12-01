using MediatR;
using ViewModels;

namespace Commands.OfficeOrder;

public record ApproveOfficeOrderRequest(
    int Id,
    string ApprovalNote,
    string ApprovedBy
) : IRequest<ResultViewModel>;
