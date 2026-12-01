using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PostingOrderNumberConfig
{
	public record SaveUpdatePostingOrderNumberConfig(
		Expression<Func<rab.Models.PostingOrderNumberConfig, bool>> expression,
		rab.Models.PostingOrderNumberConfig Model
	) : IRequest<ResultViewModel>;
}
