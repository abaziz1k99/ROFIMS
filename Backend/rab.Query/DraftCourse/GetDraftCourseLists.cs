using MediatR;
using ViewModels;

namespace Queries.DraftCourse;

public record GetDraftCourseListsRequest : IRequest<List<DraftCourseListDto>>;
