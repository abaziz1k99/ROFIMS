using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.BankAccInfo
{

	public record SaveUpdateBankAccInfo(Expression<Func<rab.Models.BankAccInfo,bool>>expression,rab.Models.BankAccInfo Model): IRequest<ResultViewModel>;

}
