using MediatR;
using ViewModels;

namespace Commands.RftsCourseRef;

/// <summary>Soft-delete (IsDeleted = true) an RFTS course / reference row.</summary>
public record DeleteRftsCourseRefRequest(int Id, string LastUpdatedBy = null)
    : IRequest<ResultViewModel>;
