using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.ForeignVisitFamilyInfo
{

	public record SaveUpdateForeignVisitFamilyInfo(Expression<Func<rab.Models.ForeignVisitFamilyInfo,bool>>expression,rab.Models.ForeignVisitFamilyInfo Model): IRequest<ResultViewModel>;

}
