using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.MotherOrgOfficeHead
{
	public record InsertMotherOrgOfficeHead(rab.Models.MotherOrgOfficeHead Model) : IRequest<ResultViewModel>;
}
