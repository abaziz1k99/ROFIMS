using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.NoteSheetApproveInfo
{

	public record UpdateNoteSheetApproveInfo(rab.Models.NoteSheetApproveInfo Model): IRequest<ResultViewModel>;

}
