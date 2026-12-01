using MediatR;
using System.Linq.Expressions;namespace Queries.AdditionalRemarksInfo
{

	public record GetAllAdditionalRemarksInfo(): IRequest<IQueryable<rab.Models.AdditionalRemarksInfo>>;

}
