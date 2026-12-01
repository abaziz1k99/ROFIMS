using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.NomineeInfo
{

	public record SaveUpdateNomineeInfo(Expression<Func<rab.Models.NomineeInfo,bool>>expression,rab.Models.NomineeInfo Model): IRequest<ResultViewModel>;

}
