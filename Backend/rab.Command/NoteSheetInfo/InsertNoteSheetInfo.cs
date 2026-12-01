using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.NoteSheetInfo
{

	public record InsertNoteSheetInfo(rab.Models.NoteSheetInfo Model): IRequest<ResultViewModel>;

}
