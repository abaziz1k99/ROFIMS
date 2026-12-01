using MediatR;
using ViewModels;

namespace Commands.IdentityUserMapping
{
    public record ClearIdentityUserMapping(string IdentityUserId) : IRequest<ResultViewModel>;
}
