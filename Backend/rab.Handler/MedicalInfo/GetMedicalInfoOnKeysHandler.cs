using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.MedicalInfo;

namespace Handler.MedicalInfo
{
	public class GetMedicalInfoOnKeysHandler : IRequestHandler<GetMedicalInfoOnKeys, IQueryable<rab.Models.MedicalInfo>>
	{
		private readonly IMedicalInfo imedicalinfo;
		public GetMedicalInfoOnKeysHandler(IMedicalInfo _imedicalinfo)
		{
			imedicalinfo = _imedicalinfo;
		}
		public async Task<IQueryable<rab.Models.MedicalInfo>> Handle(GetMedicalInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imedicalinfo.FindByConditionAsync(x=> x.MedicalInfoId == request.MedicalInfoId & x.EmployeeId == request.EmployeeId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
