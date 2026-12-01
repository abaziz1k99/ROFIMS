using MediatR;
using System.Linq.Expressions;namespace Queries.CourseInfo
{

	public record GetCourseInfoOnKeys(Int32 EmployeeId,Int32 CourseId): IRequest<IQueryable<rab.Models.CourseInfo>>;

}
