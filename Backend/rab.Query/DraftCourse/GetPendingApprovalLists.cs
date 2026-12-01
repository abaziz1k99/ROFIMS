using MediatR;
using ViewModels;

namespace Queries.DraftCourse;

public record GetPendingApprovalListsRequest : IRequest<List<DraftCourseListDto>>;
