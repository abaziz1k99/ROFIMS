using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.CourseInfo;

namespace Handler.CourseInfo
{
	public class GetCourseInfoOnKeysHandler : IRequestHandler<GetCourseInfoOnKeys, IQueryable<rab.Models.CourseInfo>>
	{
		private readonly ICourseInfo icourseinfo;
		public GetCourseInfoOnKeysHandler(ICourseInfo _icourseinfo)
		{
			icourseinfo = _icourseinfo;
		}
		public async Task<IQueryable<rab.Models.CourseInfo>> Handle(GetCourseInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await icourseinfo.FindByConditionAsync(x=> x.EmployeeId == request.EmployeeId & x.CourseId == request.CourseId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
