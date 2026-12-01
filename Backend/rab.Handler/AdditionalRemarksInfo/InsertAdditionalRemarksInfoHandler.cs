using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.AdditionalRemarksInfo;

namespace Handler.AdditionalRemarksInfo
{
	public class InsertAdditionalRemarksInfoHandler : IRequestHandler<InsertAdditionalRemarksInfo, ResultViewModel>
	{
		private readonly IAdditionalRemarksInfo iadditionalremarksinfo;
		public InsertAdditionalRemarksInfoHandler(IAdditionalRemarksInfo _iadditionalremarksinfo)
		{
			iadditionalremarksinfo = _iadditionalremarksinfo;
		}
		public async Task<ResultViewModel> Handle(InsertAdditionalRemarksInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iadditionalremarksinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
