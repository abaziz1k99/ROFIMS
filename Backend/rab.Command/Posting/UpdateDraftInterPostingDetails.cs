using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Commands.Posting;

public record UpdateDraftInterPostingDetailItem(int Id, int? TransferRabUnitId, string Remarks, string InterPostingRemark = null, string InterPostingRemarkType = null, bool UpdateInterPostingRemark = false);

public record UpdateDraftInterPostingDetailsRequest(List<UpdateDraftInterPostingDetailItem> Items) : IRequest<ResultViewModel>;
