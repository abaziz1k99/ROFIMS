using MediatR;
using ViewModels;

namespace Commands.Posting;

public record UpdateDraftNewPostingRequest(
    int Id,
    string DraftPostingNo,
    string DraftPostingDate,
    string DraftPostingStatus,
    string EmployeeTypeIds = null
) : IRequest<ResultViewModel>;
