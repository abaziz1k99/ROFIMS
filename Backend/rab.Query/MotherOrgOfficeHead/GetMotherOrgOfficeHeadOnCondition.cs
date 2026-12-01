using System;
using System.Linq.Expressions;
using MediatR;

namespace Queries.MotherOrgOfficeHead
{
	public record GetMotherOrgOfficeHeadOnCondition(
		Expression<Func<rab.Models.MotherOrgOfficeHead, bool>> expression
	) : IRequest<IQueryable<rab.Models.MotherOrgOfficeHead>>;
}
