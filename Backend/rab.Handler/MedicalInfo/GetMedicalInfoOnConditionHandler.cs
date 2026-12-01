using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.MedicalInfo;

namespace Handler.MedicalInfo
{
	public class GetMedicalInfoOnConditionHandler : IRequestHandler<GetMedicalInfoOnCondition, IQueryable<rab.Models.MedicalInfo>>
	{
		private readonly IMedicalInfo imedicalinfo;
		public GetMedicalInfoOnConditionHandler(IMedicalInfo _imedicalinfo)
		{
			imedicalinfo = _imedicalinfo;
		}
		public async Task<IQueryable<rab.Models.MedicalInfo>> Handle(GetMedicalInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imedicalinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
