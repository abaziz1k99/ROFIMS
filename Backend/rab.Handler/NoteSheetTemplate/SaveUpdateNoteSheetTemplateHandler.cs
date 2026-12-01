using MediatR;
using Interfaces;
using ViewModels;
using Commands.NoteSheetTemplate;

namespace Handler.NoteSheetTemplate
{
    public class SaveUpdateNoteSheetTemplateHandler : IRequestHandler<SaveUpdateNoteSheetTemplate, ResultViewModel>
    {
        private readonly INoteSheetTemplate inotesheettemplate;
        public SaveUpdateNoteSheetTemplateHandler(INoteSheetTemplate _inotesheettemplate)
        {
            inotesheettemplate = _inotesheettemplate;
        }
        public async Task<ResultViewModel> Handle(SaveUpdateNoteSheetTemplate request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await inotesheettemplate.SaveUpdateAsync(request.expression, request.Model);
                return data;
            }
            catch (Exception) { throw; }
        }
    }
}
