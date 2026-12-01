using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.CorpsOffice
{
	public record InsertCorpsOffice(rab.Models.CorpsOffice Model) : IRequest<ResultViewModel>;
}
