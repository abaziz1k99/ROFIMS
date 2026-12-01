using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.Bank
{

	public record UpdateBank(rab.Models.Bank Model): IRequest<ResultViewModel>;

}
