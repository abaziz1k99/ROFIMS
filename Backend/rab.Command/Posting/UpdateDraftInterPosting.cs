using MediatR;
using ViewModels;

namespace Commands.Posting;

public record UpdateDraftInterPostingRequest(
    int Id,
    string DraftInterPostingNo,
    string DraftInterPostingDate,
    string DraftInterPostingStatus,
    string EmployeeTypeIds = null
) : IRequest<ResultViewModel>;
