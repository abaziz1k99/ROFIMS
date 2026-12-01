using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.EducationInfo;

namespace Handler.EducationInfo
{
	public class GetEducationInfoOnConditionHandler : IRequestHandler<GetEducationInfoOnCondition, IQueryable<rab.Models.EducationInfo>>
	{
		private readonly IEducationInfo ieducationinfo;
		public GetEducationInfoOnConditionHandler(IEducationInfo _ieducationinfo)
		{
			ieducationinfo = _ieducationinfo;
		}
		public async Task<IQueryable<rab.Models.EducationInfo>> Handle(GetEducationInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ieducationinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
