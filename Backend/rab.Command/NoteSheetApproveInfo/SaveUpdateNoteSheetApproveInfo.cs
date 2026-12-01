using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.NoteSheetApproveInfo
{

	public record SaveUpdateNoteSheetApproveInfo(Expression<Func<rab.Models.NoteSheetApproveInfo,bool>>expression,rab.Models.NoteSheetApproveInfo Model): IRequest<ResultViewModel>;

}
