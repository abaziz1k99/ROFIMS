using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.BankBranch
{

    public record UpdateBankBranch(rab.Models.BankBranch Model) : IRequest<ResultViewModel>;

}
