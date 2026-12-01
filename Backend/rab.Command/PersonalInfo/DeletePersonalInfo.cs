using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PersonalInfo
{

	public record DeletePersonalInfo(Int32 EmployeeID): IRequest<ResultViewModel>;

}
