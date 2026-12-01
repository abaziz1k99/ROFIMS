using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.ExBdLeaveApplication
{

	public record SaveUpdateExBdLeaveApplication(Expression<Func<rab.Models.ExBdLeaveApplication,bool>>expression,rab.Models.ExBdLeaveApplication Model): IRequest<ResultViewModel>;

}
