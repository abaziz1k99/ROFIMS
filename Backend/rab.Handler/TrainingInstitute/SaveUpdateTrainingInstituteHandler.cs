using MediatR;
using Interfaces;
using ViewModels;
using Commands.TrainingInstitute;

namespace Handler.TrainingInstitute
{
	public class SaveUpdateTrainingInstituteHandler : IRequestHandler<SaveUpdateTrainingInstitute, ResultViewModel>
	{
		private readonly ITrainingInstitute itraininginstitute;
		public SaveUpdateTrainingInstituteHandler(ITrainingInstitute _itraininginstitute)
		{
			itraininginstitute = _itraininginstitute;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateTrainingInstitute request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await itraininginstitute.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
