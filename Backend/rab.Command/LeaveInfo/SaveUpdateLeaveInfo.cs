using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.LeaveInfo
{

	public record SaveUpdateLeaveInfo(Expression<Func<rab.Models.LeaveInfo,bool>>expression,rab.Models.LeaveInfo Model): IRequest<ResultViewModel>;

}
