using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RabIdSerial
{

	public record DeleteRabIdSerial(Int32 RabIdSerialId): IRequest<ResultViewModel>;

}
