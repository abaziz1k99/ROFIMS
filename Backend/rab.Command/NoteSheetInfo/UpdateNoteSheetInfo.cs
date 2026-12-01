using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.NoteSheetInfo
{

	public record UpdateNoteSheetInfo(rab.Models.NoteSheetInfo Model): IRequest<ResultViewModel>;

}
