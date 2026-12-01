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
	public class DeleteAdditionalRemarksInfoHandler : IRequestHandler<DeleteAdditionalRemarksInfo, ResultViewModel>
	{
		private readonly IAdditionalRemarksInfo iadditionalremarksinfo;
		public DeleteAdditionalRemarksInfoHandler(IAdditionalRemarksInfo _iadditionalremarksinfo)
		{
			iadditionalremarksinfo = _iadditionalremarksinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteAdditionalRemarksInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iadditionalremarksinfo.DeleteAsync(x=> x.AdditionalRemarksId == request.AdditionalRemarksId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
