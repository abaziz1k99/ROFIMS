using MediatR;

namespace Queries.CorpsOffice
{
	public record GetCorpsOfficeOnKeys(int CorpsOfficeId) : IRequest<IQueryable<rab.Models.CorpsOffice>>;
}
