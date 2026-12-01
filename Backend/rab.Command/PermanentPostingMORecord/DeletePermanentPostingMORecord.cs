using MediatR;
using ViewModels;

namespace Commands.PermanentPostingMORecord
{
    public record DeletePermanentPostingMORecord(int Id) : IRequest<ResultViewModel>;
}
