using rab.Models;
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
	public class GetEducationInfoOnKeysHandler : IRequestHandler<GetEducationInfoOnKeys, IQueryable<rab.Models.EducationInfo>>
	{
		private readonly IEducationInfo ieducationinfo;
		public GetEducationInfoOnKeysHandler(IEducationInfo _ieducationinfo)
		{
			ieducationinfo = _ieducationinfo;
		}
		public async Task<IQueryable<rab.Models.EducationInfo>> Handle(GetEducationInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ieducationinfo.FindByConditionAsync(x=> x.EmployeeId == request.EmployeeId & x.EducationId == request.EducationId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
