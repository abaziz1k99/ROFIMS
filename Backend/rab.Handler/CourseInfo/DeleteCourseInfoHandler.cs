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
	public class DeleteCourseInfoHandler : IRequestHandler<DeleteCourseInfo, ResultViewModel>
	{
		private readonly ICourseInfo icourseinfo;
		public DeleteCourseInfoHandler(ICourseInfo _icourseinfo)
		{
			icourseinfo = _icourseinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteCourseInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await icourseinfo.DeleteAsync(x=> x.EmployeeId == request.EmployeeId & x.CourseId == request.CourseId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
