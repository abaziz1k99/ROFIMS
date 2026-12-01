using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.CommonCode
{

	public record SaveUpdateCommonCode(Expression<Func<rab.Models.CommonCode,bool>>expression,rab.Models.CommonCode Model): IRequest<ResultViewModel>;

}
