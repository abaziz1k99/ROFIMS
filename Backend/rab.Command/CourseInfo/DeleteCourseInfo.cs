using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.CourseInfo
{

	public record DeleteCourseInfo(Int32 EmployeeId,Int32 CourseId): IRequest<ResultViewModel>;

}
