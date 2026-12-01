using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.CourseInfo;

namespace Handler.CourseInfo
{
	public class UpdateCourseInfoHandler : IRequestHandler<UpdateCourseInfo, ResultViewModel>
	{
		private readonly ICourseInfo icourseinfo;
		public UpdateCourseInfoHandler(ICourseInfo _icourseinfo)
		{
			icourseinfo = _icourseinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateCourseInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await icourseinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
