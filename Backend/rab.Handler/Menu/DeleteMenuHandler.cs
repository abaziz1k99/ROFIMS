using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.Menu;

namespace Handler.Menu
{
	public class DeleteMenuHandler : IRequestHandler<DeleteMenu, ResultViewModel>
	{
		private readonly IMenu imenu;
		public DeleteMenuHandler(IMenu _imenu)
		{
			imenu = _imenu;
		}
		public async Task<ResultViewModel> Handle(DeleteMenu request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imenu.DeleteAsync(x=> x.Id == request.Id);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
