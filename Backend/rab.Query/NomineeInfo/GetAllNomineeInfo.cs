using MediatR;
using System.Linq.Expressions;namespace Queries.NomineeInfo
{

	public record GetAllNomineeInfo(): IRequest<IQueryable<rab.Models.NomineeInfo>>;

}
