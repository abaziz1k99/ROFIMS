using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RankConfirmationInfo
{

	public record UpdateRankConfirmationInfo(rab.Models.RankConfirmationInfo Model): IRequest<ResultViewModel>;

}
