using rab.Models;
using System;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.MotherOrgOfficeHead;

namespace Handler.MotherOrgOfficeHead
{
	public class DeleteMotherOrgOfficeHeadHandler : IRequestHandler<DeleteMotherOrgOfficeHead, ResultViewModel>
	{
		private readonly IMotherOrgOfficeHead _repo;
		public DeleteMotherOrgOfficeHeadHandler(IMotherOrgOfficeHead repo)
		{
			_repo = repo;
		}
		public async Task<ResultViewModel> Handle(DeleteMotherOrgOfficeHead request, CancellationToken cancellationToken)
		{
			try
			{
				return await _repo.DeleteAsync(x => x.OrgHeadId == request.OrgHeadId);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
