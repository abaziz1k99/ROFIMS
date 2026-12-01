using ViewModels;
using MediatR;

namespace Commands.MotherOrgOfficeHead
{
	public record DeleteMotherOrgOfficeHead(int OrgHeadId) : IRequest<ResultViewModel>;
}
