using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.NoteSheetTemplate;

namespace Handler.NoteSheetTemplate
{
    public class GetNoteSheetTemplateOnConditionHandler : IRequestHandler<GetNoteSheetTemplateOnCondition, IQueryable<rab.Models.NoteSheetTemplate>>
    {
        private readonly INoteSheetTemplate inotesheettemplate;
        public GetNoteSheetTemplateOnConditionHandler(INoteSheetTemplate _inotesheettemplate)
        {
            inotesheettemplate = _inotesheettemplate;
        }
        public async Task<IQueryable<rab.Models.NoteSheetTemplate>> Handle(GetNoteSheetTemplateOnCondition request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await inotesheettemplate.FindByConditionAsync(request.expression);
                return data;
            }
            catch (Exception) { throw; }
        }
    }
}
