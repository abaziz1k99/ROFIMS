using MediatR;

namespace Queries.CorpsOffice
{
	public record GetAllCorpsOffice() : IRequest<IQueryable<rab.Models.CorpsOffice>>;
}
