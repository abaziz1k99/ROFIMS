using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PersonalInfo
{

	public record SaveUpdatePersonalInfo(Expression<Func<rab.Models.PersonalInfo,bool>>expression,rab.Models.PersonalInfo Model): IRequest<ResultViewModel>;

}
