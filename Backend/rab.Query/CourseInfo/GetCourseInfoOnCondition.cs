using MediatR;
using System.Linq.Expressions;namespace Queries.CourseInfo
{

	public record GetCourseInfoOnCondition(Expression<Func<rab.Models.CourseInfo, bool>> expression): IRequest<IQueryable<rab.Models.CourseInfo>>;

}
