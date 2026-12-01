using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.TrainingInstitute;

namespace Handler.TrainingInstitute
{
	public class UpdateTrainingInstituteHandler : IRequestHandler<UpdateTrainingInstitute, ResultViewModel>
	{
		private readonly ITrainingInstitute itraininginstitute;
		public UpdateTrainingInstituteHandler(ITrainingInstitute _itraininginstitute)
		{
			itraininginstitute = _itraininginstitute;
		}
		public async Task<ResultViewModel> Handle(UpdateTrainingInstitute request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await itraininginstitute.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
