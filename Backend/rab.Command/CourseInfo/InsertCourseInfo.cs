using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.CourseInfo
{

	public record InsertCourseInfo(rab.Models.CourseInfo Model): IRequest<ResultViewModel>;

}
