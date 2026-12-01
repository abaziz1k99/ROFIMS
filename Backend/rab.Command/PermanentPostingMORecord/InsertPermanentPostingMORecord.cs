using MediatR;
using ViewModels;

namespace Commands.PermanentPostingMORecord
{
    public record InsertPermanentPostingMORecord(rab.Models.PermanentPostingMORecord Model) : IRequest<ResultViewModel>;
}
