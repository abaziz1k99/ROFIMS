using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.EducationInfo
{

	public record DeleteEducationInfo(Int32 EmployeeId,Int32 EducationId): IRequest<ResultViewModel>;

}
