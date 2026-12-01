using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.Bank
{

	public record DeleteBank(Int32 BankId): IRequest<ResultViewModel>;

}
