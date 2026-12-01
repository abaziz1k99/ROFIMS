using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.BankAccInfo
{

	public record UpdateBankAccInfo(rab.Models.BankAccInfo Model): IRequest<ResultViewModel>;

}
