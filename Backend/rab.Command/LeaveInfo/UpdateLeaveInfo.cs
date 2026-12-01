using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.LeaveInfo
{

	public record UpdateLeaveInfo(rab.Models.LeaveInfo Model): IRequest<ResultViewModel>;

}
