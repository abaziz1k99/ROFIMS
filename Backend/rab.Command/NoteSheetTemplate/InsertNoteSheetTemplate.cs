using System;
using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.NoteSheetTemplate
{
    public record InsertNoteSheetTemplate(rab.Models.NoteSheetTemplate Model) : IRequest<ResultViewModel>;
}
