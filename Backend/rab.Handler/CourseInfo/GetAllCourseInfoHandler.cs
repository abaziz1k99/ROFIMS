using  rab.Models;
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
	public class GetAllCourseInfoHandler : IRequestHandler<GetAllCourseInfo, IQueryable<rab.Models.CourseInfo>>
	{
		private readonly ICourseInfo icourseinfo;
		public GetAllCourseInfoHandler(ICourseInfo _icourseinfo)
		{
			icourseinfo = _icourseinfo;
		}
		public async Task<IQueryable<rab.Models.CourseInfo>> Handle(GetAllCourseInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await icourseinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
