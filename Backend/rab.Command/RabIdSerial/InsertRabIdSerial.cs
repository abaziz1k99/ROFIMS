using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RabIdSerial
{

	public record InsertRabIdSerial(rab.Models.RabIdSerial Model): IRequest<ResultViewModel>;

}
