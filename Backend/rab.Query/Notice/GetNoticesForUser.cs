using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.Notice
{
	/// <summary>Active, non-expired notices visible to a given Identity user
	/// (AudienceType = "All", or the user is an explicit recipient).</summary>
	public record GetNoticesForUser(string UserId) : IRequest<List<NoticeListDto>>;
}
