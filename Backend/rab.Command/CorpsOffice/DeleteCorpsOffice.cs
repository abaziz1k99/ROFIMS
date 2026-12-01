using ViewModels;
using MediatR;

namespace Commands.CorpsOffice
{
	public record DeleteCorpsOffice(int CorpsOfficeId) : IRequest<ResultViewModel>;
}
