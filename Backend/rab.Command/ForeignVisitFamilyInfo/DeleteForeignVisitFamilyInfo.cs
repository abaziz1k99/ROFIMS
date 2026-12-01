using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.ForeignVisitFamilyInfo
{

	public record DeleteForeignVisitFamilyInfo(Int32 EmployeeId,Int32 ForeignVisitFamilyId): IRequest<ResultViewModel>;

}
