using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.DisciplineInfo
{

	public record DeleteDisciplineInfo(Int32 EmployeeId,Int32 DisciplineId): IRequest<ResultViewModel>;

}
