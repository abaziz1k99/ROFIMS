using MediatR;
using Interfaces;
using ViewModels;
using Commands.CourseInfo;

namespace Handler.CourseInfo
{
	public class SaveUpdateCourseInfoHandler : IRequestHandler<SaveUpdateCourseInfo, ResultViewModel>
	{
		private readonly ICourseInfo icourseinfo;
		public SaveUpdateCourseInfoHandler(ICourseInfo _icourseinfo)
		{
			icourseinfo = _icourseinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateCourseInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await icourseinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
