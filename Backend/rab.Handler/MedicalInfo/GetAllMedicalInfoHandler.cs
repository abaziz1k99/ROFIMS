using  rab.Models;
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
	public class GetAllMedicalInfoHandler : IRequestHandler<GetAllMedicalInfo, IQueryable<rab.Models.MedicalInfo>>
	{
		private readonly IMedicalInfo imedicalinfo;
		public GetAllMedicalInfoHandler(IMedicalInfo _imedicalinfo)
		{
			imedicalinfo = _imedicalinfo;
		}
		public async Task<IQueryable<rab.Models.MedicalInfo>> Handle(GetAllMedicalInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imedicalinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
