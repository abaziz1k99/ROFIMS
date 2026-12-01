using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.EducationInfo
{

	public record SaveUpdateEducationInfo(Expression<Func<rab.Models.EducationInfo,bool>>expression,rab.Models.EducationInfo Model): IRequest<ResultViewModel>;

}
