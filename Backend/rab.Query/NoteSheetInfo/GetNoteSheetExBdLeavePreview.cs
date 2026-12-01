using MediatR;
using rab.Models;

namespace Queries.NoteSheetInfo;

/// <summary>
/// Gets the combined ExBD Leave notesheet preview data (notesheet + application + employee)
/// from vw_NoteSheetExBdLeavePreview in a single query.
/// </summary>
public record GetNoteSheetExBdLeavePreview(int NoteSheetId) : IRequest<NoteSheetExBdLeavePreview>;
