using MediatR;
using System.Linq.Expressions;namespace Queries.FamilyInfo
{

	public record GetAllFamilyInfo(): IRequest<IQueryable<rab.Models.FamilyInfo>>;

}
