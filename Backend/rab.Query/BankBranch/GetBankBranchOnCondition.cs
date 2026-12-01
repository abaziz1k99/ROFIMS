using MediatR;
using System.Linq.Expressions;
namespace Queries.BankBranch
{

    public record GetBankBranchOnCondition(Expression<Func<rab.Models.BankBranch, bool>> expression) : IRequest<IQueryable<rab.Models.BankBranch>>;

}
