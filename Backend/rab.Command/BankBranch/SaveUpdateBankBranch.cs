using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.BankBranch
{

    public record SaveUpdateBankBranch(Expression<Func<rab.Models.BankBranch, bool>> expression, rab.Models.BankBranch Model) : IRequest<ResultViewModel>;

}
