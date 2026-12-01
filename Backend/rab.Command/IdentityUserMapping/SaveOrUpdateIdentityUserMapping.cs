using MediatR;
using ViewModels;

namespace Commands.IdentityUserMapping
{
    public record SaveOrUpdateIdentityUserMapping(
        string IdentityUserId,
        int EmployeeId,
        string InsertBy,
        string UpdateBy) : IRequest<ResultViewModel>;
}
