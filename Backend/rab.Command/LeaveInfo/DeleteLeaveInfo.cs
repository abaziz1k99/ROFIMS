using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.LeaveInfo
{

	public record DeleteLeaveInfo(Int32 EmployeeId,Int32 LeaveId): IRequest<ResultViewModel>;

}
