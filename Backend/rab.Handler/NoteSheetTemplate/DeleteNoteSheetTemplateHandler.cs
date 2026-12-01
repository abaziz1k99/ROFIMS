using rab.Models;
using System;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.NoteSheetTemplate;

namespace Handler.NoteSheetTemplate
{
    public class DeleteNoteSheetTemplateHandler : IRequestHandler<DeleteNoteSheetTemplate, ResultViewModel>
    {
        private readonly INoteSheetTemplate inotesheettemplate;
        public DeleteNoteSheetTemplateHandler(INoteSheetTemplate _inotesheettemplate)
        {
            inotesheettemplate = _inotesheettemplate;
        }
        public async Task<ResultViewModel> Handle(DeleteNoteSheetTemplate request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await inotesheettemplate.DeleteAsync(x => x.NoteSheetTemplateId == request.NoteSheetTemplateId);
                return data;
            }
            catch (Exception) { throw; }
        }
    }
}
