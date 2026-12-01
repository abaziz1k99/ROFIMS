using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PresentStatusInfo
{

	public record SaveUpdatePresentStatusInfo(Expression<Func<rab.Models.PresentStatusInfo,bool>>expression,rab.Models.PresentStatusInfo Model): IRequest<ResultViewModel>;

}
