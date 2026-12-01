using MediatR;
using ViewModels;

namespace Queries.BankBranch
{
    public record GetAllPaginatedBankBranch(Pagination Paginated) : IRequest<List<rab.Models.BankBranch>>;
}
