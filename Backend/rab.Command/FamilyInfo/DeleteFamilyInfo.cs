using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.FamilyInfo
{

	public record DeleteFamilyInfo(Int32 EmployeeId,Int32 FMID): IRequest<ResultViewModel>;

}
