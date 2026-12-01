using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.LeaveCardNumberConfig
{
	public record SaveUpdateLeaveCardNumberConfig(
		Expression<Func<rab.Models.LeaveCardNumberConfig, bool>> expression,
		rab.Models.LeaveCardNumberConfig Model
	) : IRequest<ResultViewModel>;
}
