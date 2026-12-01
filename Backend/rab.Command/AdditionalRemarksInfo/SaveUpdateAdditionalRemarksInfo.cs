using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.AdditionalRemarksInfo
{

	public record SaveUpdateAdditionalRemarksInfo(Expression<Func<rab.Models.AdditionalRemarksInfo,bool>>expression,rab.Models.AdditionalRemarksInfo Model): IRequest<ResultViewModel>;

}
