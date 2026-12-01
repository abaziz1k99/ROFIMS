using MediatR;
using rab.Models;

namespace Queries.ExBdLeaveApplication;

/// <summary>
/// Gets Ex-BD leave applications from the list view (with applicant info resolved).
/// FromDate/ToDate filter on ApplicationDate — when both null, returns all.
/// </summary>
public record GetExBdLeaveApplicationListView(DateOnly? FromDate, DateOnly? ToDate, string NoteSheetStatus = null) : IRequest<List<ExBdLeaveApplicationListView>>
{
    /// <summary>JWT user id, set by the controller. Empty/null = unrestricted (legacy/internal callers).</summary>
    public string? CurrentUserId { get; init; }
}
