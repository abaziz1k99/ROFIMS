using System;
using ViewModels;
using MediatR;

namespace Commands.NoteSheetTemplate
{
    public record DeleteNoteSheetTemplate(Int32 NoteSheetTemplateId) : IRequest<ResultViewModel>;
}
