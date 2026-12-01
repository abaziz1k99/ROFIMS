using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.ExBdLeaveApplication
{

	public record DeleteExBdLeaveApplication(Int32 ExBdLeaveApplicationId): IRequest<ResultViewModel>;

}
