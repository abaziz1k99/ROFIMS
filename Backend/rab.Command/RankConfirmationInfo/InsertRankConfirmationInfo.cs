using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RankConfirmationInfo
{

	public record InsertRankConfirmationInfo(rab.Models.RankConfirmationInfo Model): IRequest<ResultViewModel>;

}
