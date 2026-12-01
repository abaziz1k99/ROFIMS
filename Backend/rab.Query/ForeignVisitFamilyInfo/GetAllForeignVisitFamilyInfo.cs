using MediatR;
using System.Linq.Expressions;namespace Queries.ForeignVisitFamilyInfo
{

	public record GetAllForeignVisitFamilyInfo(): IRequest<IQueryable<rab.Models.ForeignVisitFamilyInfo>>;

}
