using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.NoteSheetInfo
{

	public record SaveUpdateNoteSheetInfo(Expression<Func<rab.Models.NoteSheetInfo,bool>>expression,rab.Models.NoteSheetInfo Model): IRequest<ResultViewModel>;

}
