using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Commands.Posting;

public record UpdateDraftPostingDetailItem(int Id, int? TransferRabUnitId, string Remarks, string SendingRemark = null, string SendingRemarkType = null, bool UpdateSendingRemark = false);

public record UpdateDraftPostingDetailsRequest(List<UpdateDraftPostingDetailItem> Items) : IRequest<ResultViewModel>;
