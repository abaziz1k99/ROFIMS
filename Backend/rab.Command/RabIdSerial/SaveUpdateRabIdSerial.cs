using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RabIdSerial
{

	public record SaveUpdateRabIdSerial(Expression<Func<rab.Models.RabIdSerial,bool>>expression,rab.Models.RabIdSerial Model): IRequest<ResultViewModel>;

}
