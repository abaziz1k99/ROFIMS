using MediatR;
using Interfaces;
using ViewModels;
using Commands.DisciplineInfo;

namespace Handler.DisciplineInfo
{
	public class SaveUpdateDisciplineInfoHandler : IRequestHandler<SaveUpdateDisciplineInfo, ResultViewModel>
	{
		private readonly IDisciplineInfo idisciplineinfo;
		public SaveUpdateDisciplineInfoHandler(IDisciplineInfo _idisciplineinfo)
		{
			idisciplineinfo = _idisciplineinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateDisciplineInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await idisciplineinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
