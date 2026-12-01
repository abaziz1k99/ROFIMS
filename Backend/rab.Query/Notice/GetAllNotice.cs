using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.Notice
{
	/// <summary>All notices for the admin management grid (newest first).</summary>
	public record GetAllNotice() : IRequest<List<NoticeListDto>>;
}
