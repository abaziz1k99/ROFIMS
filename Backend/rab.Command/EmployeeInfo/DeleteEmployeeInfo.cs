using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.EmployeeInfo
{

	public record DeleteEmployeeInfo(Int32 EmployeeID): IRequest<ResultViewModel>;

}
