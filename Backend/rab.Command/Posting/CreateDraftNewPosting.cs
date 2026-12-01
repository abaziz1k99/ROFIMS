using MediatR;
using ViewModels;

namespace Commands.Posting;

public record CreateDraftNewPostingRequest(
    string DraftPostingNo,
    string DraftPostingDate,
    List<int> EmployeeIds,
    string CreatedBy,
    string EmployeeTypeIds = null
) : IRequest<ResultViewModel>;
