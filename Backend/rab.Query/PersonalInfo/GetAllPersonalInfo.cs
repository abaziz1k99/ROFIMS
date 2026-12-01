using MediatR;
using System.Linq.Expressions;namespace Queries.PersonalInfo
{

	public record GetAllPersonalInfo(): IRequest<IQueryable<rab.Models.PersonalInfo>>;

}
