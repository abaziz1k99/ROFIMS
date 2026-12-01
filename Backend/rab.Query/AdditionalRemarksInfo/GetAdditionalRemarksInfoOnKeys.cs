using MediatR;
using System.Linq.Expressions;namespace Queries.AdditionalRemarksInfo
{

	public record GetAdditionalRemarksInfoOnKeys(Int32 AdditionalRemarksId): IRequest<IQueryable<rab.Models.AdditionalRemarksInfo>>;

}
