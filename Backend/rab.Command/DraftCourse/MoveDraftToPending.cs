using MediatR;
using ViewModels;

namespace Commands.DraftCourse;

/// <summary>First approval — moves a Draft list to PendingFinalApproval.</summary>
public record MoveDraftToPendingRequest(int DraftListId, string UpdatedBy = null) : IRequest<ResultViewModel>;
