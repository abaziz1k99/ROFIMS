using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.BankBranch
{

    public record DeleteBankBranch(Int32 BankBranchId) : IRequest<ResultViewModel>;

}
