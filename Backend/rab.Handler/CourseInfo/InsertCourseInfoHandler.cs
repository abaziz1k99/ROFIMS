using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.CourseInfo;

namespace Handler.CourseInfo
{
	public class InsertCourseInfoHandler : IRequestHandler<InsertCourseInfo, ResultViewModel>
	{
		private readonly ICourseInfo icourseinfo;
		public InsertCourseInfoHandler(ICourseInfo _icourseinfo)
		{
			icourseinfo = _icourseinfo;
		}
		public async Task<ResultViewModel> Handle(InsertCourseInfo request, CancellationToken cancellationToken)
		{
			try
			{
				// CourseId is IDENTITY; do not send explicit value on insert
				request.Model.CourseId = 0;
				var data = await icourseinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
