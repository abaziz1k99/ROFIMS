using MediatR;

namespace Queries.MotherOrgOfficeHead
{
	public record GetAllMotherOrgOfficeHead() : IRequest<IQueryable<rab.Models.MotherOrgOfficeHead>>;
}
