using MediatR;
using System.Linq.Expressions;
namespace Queries.BankBranch
{

    public record GetAllBankBranch() : IRequest<IQueryable<rab.Models.BankBranch>>;

}
