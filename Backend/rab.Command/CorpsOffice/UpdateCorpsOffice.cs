using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.CorpsOffice
{
	public record UpdateCorpsOffice(rab.Models.CorpsOffice Model) : IRequest<ResultViewModel>;
}
