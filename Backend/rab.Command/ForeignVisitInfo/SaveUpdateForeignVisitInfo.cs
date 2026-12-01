using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.ForeignVisitInfo
{

	public record SaveUpdateForeignVisitInfo(Expression<Func<rab.Models.ForeignVisitInfo,bool>>expression,rab.Models.ForeignVisitInfo Model): IRequest<ResultViewModel>;

}
