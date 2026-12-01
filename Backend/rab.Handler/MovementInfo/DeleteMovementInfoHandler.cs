using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.MovementInfo;

namespace Handler.MovementInfo
{
	public class DeleteMovementInfoHandler : IRequestHandler<DeleteMovementInfo, ResultViewModel>
	{
		private readonly IMovementInfo imovementinfo;
		public DeleteMovementInfoHandler(IMovementInfo _imovementinfo)
		{
			imovementinfo = _imovementinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteMovementInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imovementinfo.DeleteAsync(x => x.MovementId == request.MovementId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
