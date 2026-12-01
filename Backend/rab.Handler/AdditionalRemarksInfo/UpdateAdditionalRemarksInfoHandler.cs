using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.AdditionalRemarksInfo;

namespace Handler.AdditionalRemarksInfo
{
	public class UpdateAdditionalRemarksInfoHandler : IRequestHandler<UpdateAdditionalRemarksInfo, ResultViewModel>
	{
		private readonly IAdditionalRemarksInfo iadditionalremarksinfo;
		public UpdateAdditionalRemarksInfoHandler(IAdditionalRemarksInfo _iadditionalremarksinfo)
		{
			iadditionalremarksinfo = _iadditionalremarksinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateAdditionalRemarksInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iadditionalremarksinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
