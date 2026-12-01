using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.TrainingInstitute;

namespace Handler.TrainingInstitute
{
	public class DeleteTrainingInstituteHandler : IRequestHandler<DeleteTrainingInstitute, ResultViewModel>
	{
		private readonly ITrainingInstitute itraininginstitute;
		public DeleteTrainingInstituteHandler(ITrainingInstitute _itraininginstitute)
		{
			itraininginstitute = _itraininginstitute;
		}
		public async Task<ResultViewModel> Handle(DeleteTrainingInstitute request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await itraininginstitute.DeleteAsync(x=> x.TrainingInstituteId == request.TrainingInstituteId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
