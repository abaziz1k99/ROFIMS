using MediatR;
using ViewModels;

namespace Commands.DraftCourse;

public record AddMembersToDraftRequest(int DraftListId, List<DraftCourseMemberRequest> Members) : IRequest<ResultViewModel>;
