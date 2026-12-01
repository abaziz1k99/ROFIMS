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
	public class InsertTrainingInstituteHandler : IRequestHandler<InsertTrainingInstitute, ResultViewModel>
	{
		private readonly ITrainingInstitute itraininginstitute;
		public InsertTrainingInstituteHandler(ITrainingInstitute _itraininginstitute)
		{
			itraininginstitute = _itraininginstitute;
		}
		public async Task<ResultViewModel> Handle(InsertTrainingInstitute request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await itraininginstitute.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
