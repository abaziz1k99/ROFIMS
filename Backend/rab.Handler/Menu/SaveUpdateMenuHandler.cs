using MediatR;
using Interfaces;
using ViewModels;
using Commands.Menu;

namespace Handler.Menu
{
	public class SaveUpdateMenuHandler : IRequestHandler<SaveUpdateMenu, ResultViewModel>
	{
		private readonly IMenu imenu;
		public SaveUpdateMenuHandler(IMenu _imenu)
		{
			imenu = _imenu;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateMenu request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imenu.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
