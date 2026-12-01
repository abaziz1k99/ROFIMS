using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.CourseInfo;

namespace Handler.CourseInfo
{
	public class GetCourseInfoOnConditionHandler : IRequestHandler<GetCourseInfoOnCondition, IQueryable<rab.Models.CourseInfo>>
	{
		private readonly ICourseInfo icourseinfo;
		public GetCourseInfoOnConditionHandler(ICourseInfo _icourseinfo)
		{
			icourseinfo = _icourseinfo;
		}
		public async Task<IQueryable<rab.Models.CourseInfo>> Handle(GetCourseInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await icourseinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
