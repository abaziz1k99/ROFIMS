using MediatR;
using System.Linq.Expressions;namespace Queries.CourseInfo
{

	public record GetAllCourseInfo(): IRequest<IQueryable<rab.Models.CourseInfo>>;

}
