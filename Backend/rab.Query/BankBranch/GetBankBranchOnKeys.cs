using MediatR;
using System.Linq.Expressions;
namespace Queries.BankBranch
{

    public record GetBankBranchOnKeys(Int32 BankBranchId) : IRequest<IQueryable<rab.Models.BankBranch>>;

}
