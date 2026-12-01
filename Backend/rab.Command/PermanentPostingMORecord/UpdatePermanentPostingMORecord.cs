using MediatR;
using ViewModels;

namespace Commands.PermanentPostingMORecord
{
    public record UpdatePermanentPostingMORecord(rab.Models.PermanentPostingMORecord Model) : IRequest<ResultViewModel>;
}
