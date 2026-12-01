using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.ForeignVisitInfo
{

	public record DeleteForeignVisitInfo(Int32 EmployeeId,Int32 ForeignVisitId): IRequest<ResultViewModel>;

}
