using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.CourseInfo
{

	public record SaveUpdateCourseInfo(Expression<Func<rab.Models.CourseInfo,bool>>expression,rab.Models.CourseInfo Model): IRequest<ResultViewModel>;

}
