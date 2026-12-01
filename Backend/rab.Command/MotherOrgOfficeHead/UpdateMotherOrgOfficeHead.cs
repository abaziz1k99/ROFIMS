using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.MotherOrgOfficeHead
{
	public record UpdateMotherOrgOfficeHead(rab.Models.MotherOrgOfficeHead Model) : IRequest<ResultViewModel>;
}
