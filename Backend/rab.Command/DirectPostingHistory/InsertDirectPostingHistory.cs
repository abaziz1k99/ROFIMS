using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.DirectPostingHistory
{
    public record InsertDirectPostingHistory(rab.Models.DirectPostingHistory Model) : IRequest<ResultViewModel>;
}
