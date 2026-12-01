using MediatR;
using System.Linq.Expressions;
using ViewModels;

namespace Queries.BankBranch
{
    public record GetPaginatedBankBranchOnCondition(
        System.Linq.Expressions.Expression<Func<rab.Models.BankBranch, bool>> Expression,
        Pagination Paginated) : IRequest<List<rab.Models.BankBranch>>;
}
