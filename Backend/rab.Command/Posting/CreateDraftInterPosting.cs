using MediatR;
using ViewModels;

namespace Commands.Posting;

public record CreateDraftInterPostingRequest(
    string DraftInterPostingNo,
    string DraftInterPostingDate,
    List<int> EmployeeIds,
    string CreatedBy,
    string EmployeeTypeIds = null
) : IRequest<ResultViewModel>;
