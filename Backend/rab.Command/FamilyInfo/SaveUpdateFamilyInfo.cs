using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.FamilyInfo
{

	public record SaveUpdateFamilyInfo(Expression<Func<rab.Models.FamilyInfo,bool>>expression,rab.Models.FamilyInfo Model): IRequest<ResultViewModel>;

}
