using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.DisciplineInfo
{

	public record SaveUpdateDisciplineInfo(Expression<Func<rab.Models.DisciplineInfo,bool>>expression,rab.Models.DisciplineInfo Model): IRequest<ResultViewModel>;

}
