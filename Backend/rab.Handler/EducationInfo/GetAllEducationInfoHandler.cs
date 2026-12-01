using  rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.EducationInfo;

namespace Handler.EducationInfo
{
	public class GetAllEducationInfoHandler : IRequestHandler<GetAllEducationInfo, IQueryable<rab.Models.EducationInfo>>
	{
		private readonly IEducationInfo ieducationinfo;
		public GetAllEducationInfoHandler(IEducationInfo _ieducationinfo)
		{
			ieducationinfo = _ieducationinfo;
		}
		public async Task<IQueryable<rab.Models.EducationInfo>> Handle(GetAllEducationInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ieducationinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
