using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.EmployeeInfo
{

	public record SaveUpdateEmployeeInfo(Expression<Func<rab.Models.EmployeeInfo,bool>>expression,rab.Models.EmployeeInfo Model): IRequest<ResultViewModel>;

}
