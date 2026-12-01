using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.NomineeInfo
{

	public record DeleteNomineeInfo(Int32 EmployeeID,Int32 FMID): IRequest<ResultViewModel>;

}
