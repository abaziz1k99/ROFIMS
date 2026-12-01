using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.NoteSheetInfo
{

	public record DeleteNoteSheetInfo(Int32 NoteSheetId): IRequest<ResultViewModel>;

}
