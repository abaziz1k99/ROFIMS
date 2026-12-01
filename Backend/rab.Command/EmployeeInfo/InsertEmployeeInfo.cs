using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.EmployeeInfo
{

	public record InsertEmployeeInfo(rab.Models.EmployeeInfo Model): IRequest<ResultViewModel>;

}
