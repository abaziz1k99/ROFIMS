using MediatR;
using ViewModels;

namespace Queries.DraftCourse;

public record GetDraftCourseListByIdRequest(int Id) : IRequest<DraftCourseListDto>;
