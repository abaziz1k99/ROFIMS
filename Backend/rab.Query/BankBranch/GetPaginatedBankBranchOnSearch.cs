using MediatR;
using ViewModels;

namespace Queries.BankBranch
{
    /// <summary>
    /// Paginated search: optional searchValue (searches BranchNameEN, BranchNameBN, Location), optional bankId filter.
    /// </summary>
    public record GetPaginatedBankBranchOnSearch(string SearchValue, int? BankId, Pagination Paginated) : IRequest<List<rab.Models.BankBranch>>;
}
