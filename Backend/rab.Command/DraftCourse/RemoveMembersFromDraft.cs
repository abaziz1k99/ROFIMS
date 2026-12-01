using MediatR;
using ViewModels;

namespace Commands.DraftCourse;

public record RemoveMembersFromDraftRequest(int DraftListId, List<int> EmployeeIds) : IRequest<ResultViewModel>;
