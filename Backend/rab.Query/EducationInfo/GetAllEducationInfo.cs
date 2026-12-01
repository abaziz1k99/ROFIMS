using MediatR;
using System.Linq.Expressions;namespace Queries.EducationInfo
{

	public record GetAllEducationInfo(): IRequest<IQueryable<rab.Models.EducationInfo>>;

}
